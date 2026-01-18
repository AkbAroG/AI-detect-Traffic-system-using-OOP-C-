using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SmartTrafficManagementSystem
{
    public partial class Form1 : Form
    {
        // ===== DATABASE CONNECTION  =====
        private readonly string connectionString =
            "Data Source=AKBAROO\\SQLEXPRESS;Initial Catalog=Mytarffic;Integrated Security=True;Trust Server Certificate=True";

        // ====== Core data ======
        private readonly List<Vehicle> _vehicles;
        private readonly List<Route> _routes;

        private readonly TrafficSimulator _simulator = new();
        private readonly TrafficController _controller = new();

        private List<(Route route, int seconds)> _schedule = new();
        private int _scheduleIndex = 0;
        private int _remainingSeconds = 0;

        private readonly System.Windows.Forms.Timer _uiTimer = new System.Windows.Forms.Timer();


        public Form1()
        {
            InitializeComponent();

            _vehicles = new List<Vehicle>
            {
                new Vehicle("Car", 1.0),
                new Vehicle("Bike", 0.5),
                new Vehicle("Truck/WaterTanker", 3.0),
                new Vehicle("TukTuk/DonkeyCart", 2.0),
                new Vehicle("Cycle", 0.5),
                new Vehicle("Tempo", 2.0)
            };

            _routes = new List<Route>
            {
                new Route("North"),
                new Route("South"),
                new Route("East"),
                new Route("West")
            };

            _uiTimer.Interval = 1000;
            _uiTimer.Tick += UiTimer_Tick;

            btnSimulate.Click += (_, __) => SimulateAndRefresh();
            btnStartCycle.Click += (_, __) => StartCycle();
            btnStop.Click += (_, __) => StopCycle();

            ResetSignalsUI();
            lblCurrentGreen.Text = "Current GREEN: -";
            lblCountdown.Text = "Time Remaining: -";

            SimulateAndRefresh();
        }

        private void SimulateAndRefresh()
        {
            StopCycle();
            ResetSignalsUI();

            foreach (var route in _routes)
                _simulator.Simulate(route, _vehicles);

            _schedule = _controller.BuildGreenCycleSchedule(_routes);
            RefreshGrid();

            //  DATABASE CALL
            SaveSimulationToDatabase();
        }

        private void RefreshGrid()
        {
            dgv.Rows.Clear();

            var assigned = _schedule.ToDictionary(x => x.route.Direction, x => x.seconds);
            var order = new Dictionary<string, int>();

            for (int i = 0; i < _schedule.Count; i++)
                order[_schedule[i].route.Direction] = i + 1;

            foreach (var r in _routes)
            {
                dgv.Rows.Add(
                    r.Direction,
                    r.GetCount("Car"),
                    r.GetCount("Bike"),
                    r.GetCount("Truck/WaterTanker"),
                    r.GetCount("TukTuk/DonkeyCart"),
                    r.GetCount("Cycle"),
                    r.GetCount("Tempo"),
                    r.CalculateDensity().ToString("0.00"),
                    assigned[r.Direction],
                    order[r.Direction]
                );
            }
        }

        private void StartCycle()
        {
            _scheduleIndex = 0;
            StartCurrentStep();
        }

        private void StopCycle()
        {
            _uiTimer.Stop();
            lblCountdown.Text = "Time Remaining: -";
        }

        private void StartCurrentStep()
        {
            if (_scheduleIndex >= _schedule.Count)
                _scheduleIndex = 0;

            var current = _schedule[_scheduleIndex];
            _remainingSeconds = current.seconds;

            ResetSignalsUI();
            SetGreenUI(current.route.Direction);

            lblCurrentGreen.Text = $"Current GREEN: {current.route.Direction}";
            lblCountdown.Text = $"Time Remaining: {_remainingSeconds}s";

            _uiTimer.Start();
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            lblCountdown.Text = $"Time Remaining: {_remainingSeconds}s";

            if (_remainingSeconds <= 0)
            {
                _uiTimer.Stop();
                _scheduleIndex++;
                StartCurrentStep();
            }
        }

        private void ResetSignalsUI()
        {
            SetRed(lblNorthSignal);
            SetRed(lblSouthSignal);
            SetRed(lblEastSignal);
            SetRed(lblWestSignal);
        }

        private void SetGreenUI(string direction)
        {
            if (direction == "North") SetGreen(lblNorthSignal);
            if (direction == "South") SetGreen(lblSouthSignal);
            if (direction == "East") SetGreen(lblEastSignal);
            if (direction == "West") SetGreen(lblWestSignal);
        }

        private static void SetGreen(Label lbl)
        {
            lbl.Text = "GREEN";
            lbl.BackColor = Color.Green;
        }

        private static void SetRed(Label lbl)
        {
            lbl.Text = "RED";
            lbl.BackColor = Color.DarkRed;
        }

        // ================= DATABASE SAVE =================
        private void SaveSimulationToDatabase()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            foreach (var r in _routes)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO TrafficData
                    (Route, Car, Bike, Truck, TukTuk, Cycle, Tempo, Density)
                    VALUES
                    (@Route,@Car,@Bike,@Truck,@TukTuk,@Cycle,@Tempo,@Density)", con);

                cmd.Parameters.AddWithValue("@Route", r.Direction);
                cmd.Parameters.AddWithValue("@Car", r.GetCount("Car"));
                cmd.Parameters.AddWithValue("@Bike", r.GetCount("Bike"));
                cmd.Parameters.AddWithValue("@Truck", r.GetCount("Truck/WaterTanker"));
                cmd.Parameters.AddWithValue("@TukTuk", r.GetCount("TukTuk/DonkeyCart"));
                cmd.Parameters.AddWithValue("@Cycle", r.GetCount("Cycle"));
                cmd.Parameters.AddWithValue("@Tempo", r.GetCount("Tempo"));
                cmd.Parameters.AddWithValue("@Density", r.CalculateDensity());

                cmd.ExecuteNonQuery();
            }
        }
    }

    // ===== SAME MODELS (NO CHANGE) =====
    public class Vehicle
    {
        public string Name { get; }
        public double WeightUnit { get; }
        public Vehicle(string name, double weight) { Name = name; WeightUnit = weight; }
    }

    public class Route
    {
        public string Direction { get; }
        public Dictionary<Vehicle, int> VehicleCounts { get; } = new();
        public Route(string dir) { Direction = dir; }

        public double CalculateDensity()
        {
            double t = 0;
            foreach (var v in VehicleCounts)
                t += v.Key.WeightUnit * v.Value;
            return t;
        }

        public int GetCount(string name)
        {
            var v = VehicleCounts.Keys.FirstOrDefault(x => x.Name == name);
            return v == null ? 0 : VehicleCounts[v];
        }
    }

    public class TrafficSimulator
    {
        Random r = new();
        public void Simulate(Route route, List<Vehicle> vehicles)
        {
            route.VehicleCounts.Clear();
            foreach (var v in vehicles)
                route.VehicleCounts[v] = r.Next(0, 30);
        }
    }
    public class TrafficController
    {
        public List<(Route, int)> BuildGreenCycleSchedule(List<Route> routes)
        {
            return routes.OrderByDescending(r => r.CalculateDensity())
                         .Select((r, i) => (r, i == 0 ? 60 : 30))
                         .ToList();
        }
    }
}