using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Zaaw_Prog_w2
{
    public partial class AlgorithmParametersForm : Form
    {
        private InstancePDP _instance; //input
        private volatile bool _isAlgorithmRunning = false; 
        private volatile bool _pauseRequest = false;
        private ManualResetEvent _pauseEvent = new ManualResetEvent(true); // .set / .reset /synchronizacja

        private List<int> _bestSolutionP = null; //aktual best
        private int _bestSolutionM = int.MaxValue;
        private int _bestSolutionUncoveredD = int.MaxValue;

        private volatile int _iterationsWithoutImprovementCounter = 0;

        private long _algorithmElapsedTimeMs = -1;
        private int _algorithmActualIterations = 0;
        private string _algorithmCompletionReason = "N/A";

        private int _restartsPerformed = 0;

        public AlgorithmParametersForm(InstancePDP instance)
        {
            InitializeComponent();
            _instance = instance;

            if (this.chkWłączStopBezPoprawy != null && this.txtIteracjeBezPoprawy != null)
            {
                this.txtIteracjeBezPoprawy.Enabled = this.chkWłączStopBezPoprawy.Checked;
            }
            if (this.chkEnableRestarts != null && this.txtRestartThreshold != null)
            {
                this.txtRestartThreshold.Enabled = this.chkEnableRestarts.Checked;
            }

            UpdateUIAlgorithmState();
        }

        private void UpdateUIAlgorithmState() //pauza/wznawianie
        {
            bool controlsExist = btnStartAlgorithm != null && btnStopAlgorithm != null && btnCancelClose != null &&
                                 txtTabuListSize != null && txtMaxIterations != null &&
                                 progressBarAlgorithm != null && lblProgressStatus != null &&
                                 chkWłączStopBezPoprawy != null && txtIteracjeBezPoprawy != null &&
                                 chkEnableRestarts != null && txtRestartThreshold != null;

            if (!controlsExist) return;

            if (_isAlgorithmRunning)
            {
                btnStartAlgorithm.Text = _pauseRequest ? "Wznów" : "Pauza";
                btnStartAlgorithm.Enabled = true;
                btnStopAlgorithm.Enabled = true;
                btnCancelClose.Enabled = false;

                txtTabuListSize.Enabled = false;
                txtMaxIterations.Enabled = false;
                chkWłączStopBezPoprawy.Enabled = false;
                txtIteracjeBezPoprawy.Enabled = false;
                chkEnableRestarts.Enabled = false;
                txtRestartThreshold.Enabled = false;
            }
            else
            {
                btnStartAlgorithm.Text = "Start";
                btnStartAlgorithm.Enabled = true;
                btnStopAlgorithm.Enabled = false;
                btnCancelClose.Enabled = true;

                txtTabuListSize.Enabled = true;
                txtMaxIterations.Enabled = true;
                chkWłączStopBezPoprawy.Enabled = true;
                if (this.chkWłączStopBezPoprawy != null)
                    this.txtIteracjeBezPoprawy.Enabled = this.chkWłączStopBezPoprawy.Checked;

                chkEnableRestarts.Enabled = true;
                if (this.chkEnableRestarts != null)
                    this.txtRestartThreshold.Enabled = this.chkEnableRestarts.Checked;

                progressBarAlgorithm.Value = 0;
                lblProgressStatus.Text = "Status: Oczekuje";
            }
        }

        private void btnStartAlgorithm_Click(object sender, EventArgs e)
        {
            if (_isAlgorithmRunning)
            {
                if (_pauseRequest) { _pauseEvent.Set(); _pauseRequest = false; if (lblProgressStatus != null) lblProgressStatus.Text = "Status: Wznowiono..."; }
                else { _pauseEvent.Reset(); _pauseRequest = true; if (lblProgressStatus != null) lblProgressStatus.Text = "Status: Spauzowano..."; }
                UpdateUIAlgorithmState();
                return;
            }

            int parsedTabuSize;
            int parsedMaxIterations;
            int parsedMaxIterWithoutImprovement = int.MaxValue;
            int parsedRestartThreshold = int.MaxValue;

            if (!int.TryParse(txtTabuListSize.Text, out parsedTabuSize) || parsedTabuSize <= 0) { MessageBox.Show("Niepoprawny rozmiar listy Tabu.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTabuListSize.Focus(); return; }
            if (!int.TryParse(txtMaxIterations.Text, out parsedMaxIterations) || parsedMaxIterations <= 0) { MessageBox.Show("Niepoprawna liczba iteracji.", "Błąd ", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtMaxIterations.Focus(); return; }
            if (chkWłączStopBezPoprawy.Checked)
            {
                if (!int.TryParse(txtIteracjeBezPoprawy.Text, out parsedMaxIterWithoutImprovement) || parsedMaxIterWithoutImprovement <= 0) { MessageBox.Show("Niepoprawna wartość Iteracji bez poprawy.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtIteracjeBezPoprawy.Focus(); return; }
            }
            if (chkEnableRestarts.Checked)
            {
                if (!int.TryParse(txtRestartThreshold.Text, out parsedRestartThreshold) || parsedRestartThreshold <= 0) { MessageBox.Show("Niepoprawna wartość Progu restartu.", "Błąd ", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtRestartThreshold.Focus(); return; }
                if (chkWłączStopBezPoprawy.Checked && parsedRestartThreshold >= parsedMaxIterWithoutImprovement) { MessageBox.Show("Próg rest. musi być mniejszy niż zatrzymania", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtRestartThreshold.Focus(); return; }
            }

            _isAlgorithmRunning = true;
            _pauseRequest = false;
            _pauseEvent.Set();
            lock (this) { _bestSolutionP = null; _bestSolutionM = int.MaxValue; _bestSolutionUncoveredD = int.MaxValue; _iterationsWithoutImprovementCounter = 0; _restartsPerformed = 0; }
            progressBarAlgorithm.Value = 0;
            lblProgressStatus.Text = "Status: Rozpoczynanie...";
            UpdateUIAlgorithmState();

            //algo i bcg - nowy oniekt tabu - wszystkie info + nowy watek bcgworker
            var algorithmArgs = new TabuSearchArgs { D_instance = new List<int>(_instance.D), TabuTenure = parsedTabuSize, MaxIterations = parsedMaxIterations, MaxIterationsWithoutImprovement = parsedMaxIterWithoutImprovement, RestartThreshold = parsedRestartThreshold };
            if (backgroundWorker1 != null && !backgroundWorker1.IsBusy) { backgroundWorker1.RunWorkerAsync(algorithmArgs); } else if (backgroundWorker1 == null) { MessageBox.Show("Błąd BackgroundWorkera", "Błąd"); } else if (backgroundWorker1.IsBusy) { MessageBox.Show("Błąd BackgroundWorkera", "Błąd"); }
        }

        private void btnStopAlgorithm_Click(object sender, EventArgs e) { if (backgroundWorker1 != null && _isAlgorithmRunning && backgroundWorker1.IsBusy) { if (lblProgressStatus != null) lblProgressStatus.Text = "Status: Zatrzymywanie..."; backgroundWorker1.CancelAsync(); _pauseEvent.Set(); if (btnStopAlgorithm != null) btnStopAlgorithm.Enabled = false; } }
        private void btnCancelClose_Click(object sender, EventArgs e) { if (_isAlgorithmRunning) { MessageBox.Show("OK. Kliknij Stop.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information); return; } this.DialogResult = DialogResult.Cancel; this.Close(); }
        private void AlgorithmParametersForm_FormClosing(object sender, FormClosingEventArgs e) { if (backgroundWorker1 != null && _isAlgorithmRunning && backgroundWorker1.IsBusy) { var result = MessageBox.Show("OK. Przerwać i zamknąć?", "Przerwać?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); if (result == DialogResult.Yes) { backgroundWorker1.CancelAsync(); _pauseEvent.Set(); } else { e.Cancel = true; } } }
        private void chkEnableRestarts_CheckedChanged(object sender, EventArgs e) { if (txtRestartThreshold != null && chkEnableRestarts != null) { txtRestartThreshold.Enabled = chkEnableRestarts.Checked; } }
        private void chkWłączStopBezPoprawy_CheckedChanged(object sender, EventArgs e) { if (txtIteracjeBezPoprawy != null && chkWłączStopBezPoprawy != null) { txtIteracjeBezPoprawy.Enabled = chkWłączStopBezPoprawy.Checked; } }
        private class TabuSearchArgs { public List<int> D_instance { get; set; } public int TabuTenure { get; set; } public int MaxIterations { get; set; } public int MaxIterationsWithoutImprovement { get; set; } public int RestartThreshold { get; set; } }

        //główne
        private void TsWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker; //pob ref
            TabuSearchArgs args = e.Argument as TabuSearchArgs; // arg
            Random rand = new Random();
            _algorithmActualIterations = 0; _algorithmElapsedTimeMs = -1; _algorithmCompletionReason = "N/A"; _restartsPerformed = 0;
            Stopwatch sw = new Stopwatch(); //czas
            try
            {
                sw.Start();
                List<int> currentP = InitializeSolution(args.D_instance, rand); //pierwsze rozw losowe
                (int currentM, int currentUncD) currentEval = EvaluateSolution(currentP, args.D_instance);
                lock (this) { _bestSolutionM = currentEval.currentM; _bestSolutionUncoveredD = currentEval.currentUncD; _bestSolutionP = new List<int>(currentP); _iterationsWithoutImprovementCounter = 0; }
                Dictionary<int, int> tabuAdd = new Dictionary<int, int>(); //dwie listy tabu, latwiej czytac key-punkt val-num iter do kt jest zakaz
                Dictionary<int, int> tabuRemove = new Dictionary<int, int>();
                int penaltyFactor = (args.D_instance?.Count ?? 1) + 1;
                
                //gówne
                for (int iter = 0; iter < args.MaxIterations; iter++)
                {
                    _pauseEvent.WaitOne(Timeout.Infinite);
                    _algorithmActualIterations = iter + 1;
                    if (worker.CancellationPending) { e.Cancel = true; _algorithmCompletionReason = "Zakończone przez użytkownika"; break; }
                    
                    List<int> bestNeighborP_candidate = null; //best sol w iter
                    double bestNeighborScore_candidate = double.MaxValue; //ocena
                    bool moveWasAddOperation_candidate = false; //true - add / false - del
                    int pointInvolvedInMove_candidate = -1;
                    var uncoveredDistances = GetUncoveredDistances(currentP, args.D_instance); //niepokryte D
                    int neighborsToConsider = 50 + (uncoveredDistances.Count > 0 ? 50 : 0); //ilu sasiadow
                    
                    for (int k = 0; k < neighborsToConsider; k++)
                    {
                        var neighborData = GenerateNeighbor(currentP, args.D_instance, rand, uncoveredDistances);
                        if (neighborData.neighborP == null) continue;
                        (int m_neigh, int uncD_neigh) neighborEval = EvaluateSolution(neighborData.neighborP, args.D_instance);
                        bool isTabu;
                        if (neighborData.isAddMove) { isTabu = tabuAdd.ContainsKey(neighborData.pointInvolved) && tabuAdd[neighborData.pointInvolved] > iter; } else { isTabu = tabuRemove.ContainsKey(neighborData.pointInvolved) && tabuRemove[neighborData.pointInvolved] > iter; }
                        //kryt aspiracji
                        bool aspirationMet = false;
                        lock (this) { aspirationMet = CompareSolutions(neighborEval, (_bestSolutionM, _bestSolutionUncoveredD)) < 0; }
                        if (!isTabu || aspirationMet) 
                        {
                            double neighborScore = (double)neighborEval.uncD_neigh * penaltyFactor + neighborEval.m_neigh;
                            if (neighborScore < bestNeighborScore_candidate) { bestNeighborP_candidate = neighborData.neighborP; bestNeighborScore_candidate = neighborScore; moveWasAddOperation_candidate = neighborData.isAddMove; pointInvolvedInMove_candidate = neighborData.pointInvolved; }
                        }
                    }
                    if (bestNeighborP_candidate != null) //znaleziono dozwolonego kanndydata
                    {
                        currentP = bestNeighborP_candidate;
                        currentEval = EvaluateSolution(currentP, args.D_instance);
                        var keysToRemoveFromTabuAdd = tabuAdd.Where(kvp => kvp.Value <= iter).Select(kvp => kvp.Key).ToList();
                       //aktualizacja tabu
                        foreach (var key in keysToRemoveFromTabuAdd) tabuAdd.Remove(key);
                        var keysToRemoveFromTabuRemove = tabuRemove.Where(kvp => kvp.Value <= iter).Select(kvp => kvp.Key).ToList();
                        foreach (var key in keysToRemoveFromTabuRemove) tabuRemove.Remove(key);
                        if (moveWasAddOperation_candidate) { tabuRemove[pointInvolvedInMove_candidate] = iter + args.TabuTenure; } else { tabuAdd[pointInvolvedInMove_candidate] = iter + args.TabuTenure; }
                    }
                    bool improvementFound = false; //znaleziono lepsze
                    lock (this) { if (CompareSolutions(currentEval, (_bestSolutionM, _bestSolutionUncoveredD)) < 0) { _bestSolutionM = currentEval.currentM; _bestSolutionUncoveredD = currentEval.currentUncD; _bestSolutionP = new List<int>(currentP); improvementFound = true; } }
                    
                    //
                    if (improvementFound) { _iterationsWithoutImprovementCounter = 0; } else { _iterationsWithoutImprovementCounter++; }
                    if (args.RestartThreshold < int.MaxValue && _iterationsWithoutImprovementCounter >= args.RestartThreshold)
                    {
                        _restartsPerformed++;
                        worker.ReportProgress((int)(100.0 * (iter + 1) / args.MaxIterations), $"Restart nr {_restartsPerformed}...");
                        currentP = InitializeSolution(args.D_instance, rand);
                        currentEval = EvaluateSolution(currentP, args.D_instance);
                        tabuAdd.Clear(); tabuRemove.Clear(); _iterationsWithoutImprovementCounter = 0;
                        lock (this) { if (CompareSolutions(currentEval, (_bestSolutionM, _bestSolutionUncoveredD)) < 0) { _bestSolutionM = currentEval.currentM; _bestSolutionUncoveredD = currentEval.currentUncD; _bestSolutionP = new List<int>(currentP); } }
                        continue;
                    }
                    //war zakonczenia
                    if (args.MaxIterationsWithoutImprovement < int.MaxValue && _iterationsWithoutImprovementCounter >= args.MaxIterationsWithoutImprovement) { _algorithmCompletionReason = $"Zatrzymano: bez popr. przez {args.MaxIterationsWithoutImprovement} iteracji"; break; }
                    int progressPercent = (int)(100.0 * (iter + 1) / args.MaxIterations);
                    string statusMessage;
                    lock (this) { statusMessage = $"Iter: {iter + 1}/{args.MaxIterations}, " + $"Bez popr.: {_iterationsWithoutImprovementCounter}/{_restartsPerformed}R, " + $"Czas: {sw.ElapsedMilliseconds / 1000.0:F1}s, " + $"Best m: {_bestSolutionM}, niepokr D: {_bestSolutionUncoveredD}"; }
                    worker.ReportProgress(progressPercent, statusMessage);
                }
                if (!e.Cancel && _algorithmCompletionReason == "N/A") { _algorithmCompletionReason = "Max iteracji osiągnięty"; }
            }
            finally { if (sw.IsRunning) sw.Stop(); _algorithmElapsedTimeMs = sw.ElapsedMilliseconds; }
            lock (this) { e.Result = new List<int>(_bestSolutionP ?? new List<int>()); }
        }

        //po,ocnicze

        //add or del punkt z rozw
        private (List<int> neighborP, bool isAddMove, int pointInvolved) GenerateNeighbor(List<int> currentP, List<int> d_instance, Random rand, HashSet<int> uncoveredDistances)
        {
            bool tryAdd;
            if (uncoveredDistances.Count > 0) { tryAdd = rand.NextDouble() < 0.85; } else { tryAdd = rand.NextDouble() < 0.30; }
            if (tryAdd)
            {
                int pointToAdd = -1;
                if (uncoveredDistances.Any() && currentP.Any() && rand.NextDouble() < 0.9)
                {
                    int d_target = uncoveredDistances.ElementAt(rand.Next(uncoveredDistances.Count));
                    int p_base = currentP[rand.Next(currentP.Count)];
                    pointToAdd = rand.NextDouble() < 0.5 ? p_base + d_target : p_base - d_target;
                    if (pointToAdd < 0) pointToAdd = p_base + d_target;
                }
                if (pointToAdd <= 0 || currentP.Contains(pointToAdd))
                {
                    int max_val = Math.Max(currentP.DefaultIfEmpty(0).Max(), d_instance.DefaultIfEmpty(0).Max());
                    int range = max_val + (int)(max_val * 0.2) + 5;
                    range = Math.Max(10, range);
                    pointToAdd = rand.Next(1, range);
                }
                int attempts = 0;
                while (currentP.Contains(pointToAdd) && attempts < 20)
                {
                    int max_val = Math.Max(currentP.DefaultIfEmpty(0).Max(), d_instance.DefaultIfEmpty(0).Max());
                    int range = max_val + (int)(max_val * 0.2) + 5;
                    range = Math.Max(10, range);
                    pointToAdd = rand.Next(1, range);
                    attempts++;
                }
                if (currentP.Contains(pointToAdd)) return (null, false, -1);
                var neighborP = new List<int>(currentP) { pointToAdd };
                neighborP.Sort();
                return (neighborP, true, pointToAdd);
            }
            else
            {
                if (currentP.Count <= 2) return (null, false, -1);
                int indexToRemove = rand.Next(1, currentP.Count);
                int pointToRemove = currentP[indexToRemove];
                var neighborP = new List<int>(currentP);
                neighborP.RemoveAt(indexToRemove);
                return (neighborP, false, pointToRemove);
            }
        }

        //niepokryte
        private HashSet<int> GetUncoveredDistances(List<int> p_candidate, List<int> d_instance_original) { var p_sorted_unique = p_candidate.Distinct().OrderBy(x => x).ToList(); HashSet<int> differences_from_p = new HashSet<int>(); for (int i = 0; i < p_sorted_unique.Count; i++) { for (int j = i + 1; j < p_sorted_unique.Count; j++) { differences_from_p.Add(p_sorted_unique[j] - p_sorted_unique[i]); } } var unique_d_values_from_instance = new HashSet<int>(d_instance_original); unique_d_values_from_instance.ExceptWith(differences_from_p); return unique_d_values_from_instance; }

        //rozw startowe
        private List<int> InitializeSolution(List<int> d_instance, Random rand)
        {
            if (d_instance == null || !d_instance.Any()) return new List<int> { 0 };
            var p_set = new SortedSet<int> { 0 };
            int max_d_val = d_instance.DefaultIfEmpty(0).Max(); 
            int initial_p_size_target = Math.Min(Math.Max(3, d_instance.Count / 5), 10);
            if (max_d_val > 0) p_set.Add(max_d_val);
            while (p_set.Count < initial_p_size_target)
            {
                int range = max_d_val + (max_d_val / 4) + 2;
                range = Math.Max(10, range); 
                int random_point = rand.Next(1, range);
                if (random_point > 0) p_set.Add(random_point);
                if (p_set.Count >= d_instance.Count + 2 || p_set.Count > 20) break;
            }
            return p_set.ToList();
        }

        //jakosc
        private (int m, int uncoveredD) EvaluateSolution(List<int> p_candidate, List<int> d_instance_original) { if (p_candidate == null || !p_candidate.Any()) return (int.MaxValue, d_instance_original?.Distinct().Count() ?? 0); HashSet<int> differences_from_p = new HashSet<int>(); List<int> p_sorted_unique = p_candidate.Distinct().OrderBy(x => x).ToList(); for (int i = 0; i < p_sorted_unique.Count; i++) { for (int j = i + 1; j < p_sorted_unique.Count; j++) { differences_from_p.Add(p_sorted_unique[j] - p_sorted_unique[i]); } } if (d_instance_original == null || !d_instance_original.Any()) return (p_sorted_unique.Count, 0); int uncovered_unique_d_count = 0; var unique_d_values_from_instance = new HashSet<int>(d_instance_original); foreach (int d_val in unique_d_values_from_instance) { if (!differences_from_p.Contains(d_val)) { uncovered_unique_d_count++; } } return (p_sorted_unique.Count, uncovered_unique_d_count); }
        private int CompareSolutions((int m, int uncD) sol1, (int m, int uncD) sol2) { if (sol1.uncD < sol2.uncD) return -1; if (sol1.uncD > sol2.uncD) return 1; if (sol1.m < sol2.m) return -1; if (sol1.m > sol2.m) return 1; return 0; }
        private void TsWorker_ProgressChanged(object sender, ProgressChangedEventArgs e) { if (progressBarAlgorithm != null) progressBarAlgorithm.Value = Math.Min(progressBarAlgorithm.Maximum, Math.Max(progressBarAlgorithm.Minimum, e.ProgressPercentage)); if (lblProgressStatus != null) lblProgressStatus.Text = e.UserState as string; }

        private void TsWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) //progress bar
        {
            _isAlgorithmRunning = false;
            _pauseEvent.Set();
            _pauseRequest = false;
            UpdateUIAlgorithmState();
            List<int> resultToShow = null;
            if (e.Cancelled)
            {
                string msg = "Anulowany przez użytkownika.";
                lock (this) { if (_bestSolutionP != null && _bestSolutionP.Any()) { resultToShow = new List<int>(_bestSolutionP); msg += "\nWyświetlanie najlepszego wyniku do momentu anulowania."; } else { msg += "\nNie znaleziono jeszcze żadnego rozwiązania."; } }
                if (lblProgressStatus != null) lblProgressStatus.Text = msg.Split('\n')[0].Replace("\n", " ");
                MessageBox.Show(msg.Split('\n')[0], "Anulowano", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (e.Error != null)
            {
                _algorithmCompletionReason = $"Algorytm error: {e.Error.Message}";
                string msg = $"Błąd: {e.Error.Message}";
                if (lblProgressStatus != null) lblProgressStatus.Text = "Status: Błąd";
                MessageBox.Show(msg + "\n\nStackTrace: " + e.Error.StackTrace, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (e.Result is List<int> finalP_from_event && finalP_from_event.Any()) { resultToShow = finalP_from_event; } else { lock (this) { if (_bestSolutionP != null && _bestSolutionP.Any()) { resultToShow = new List<int>(_bestSolutionP); } } }
                if (lblProgressStatus != null) lblProgressStatus.Text = "Status: Ukończono.";
            }
            ShowResults(resultToShow);
            if (!e.Cancelled && e.Error == null) { this.DialogResult = DialogResult.OK; }
        }

        private void ShowResults(List<int> resultP)
        {
            StringBuilder sb = new StringBuilder();

            //Info o wynikach
            sb.AppendLine("--- Informacje o wykonaniu ---");
            if (_algorithmElapsedTimeMs >= 0)
            {
                sb.AppendLine($"Status zakończenia: {_algorithmCompletionReason}");
                sb.AppendLine($"Czas wykonania algorytmu: {_algorithmElapsedTimeMs / 1000.0:F3} s ({_algorithmElapsedTimeMs} ms)");
                sb.AppendLine($"Faktyczna liczba iteracji: {_algorithmActualIterations}");
                sb.AppendLine($"Wykonano restartów: {_restartsPerformed}");
            }
            else
            {
                sb.AppendLine("Info niekompletne.");
                if (!string.IsNullOrEmpty(_algorithmCompletionReason) && _algorithmCompletionReason != "N/A")
                {
                    sb.AppendLine($"Przyczyna zakończenia: {_algorithmCompletionReason}");
                }
            }
            sb.AppendLine();

            sb.AppendLine("--- Parametry uruchomienia ---");
            string tabuParam = txtTabuListSize?.Text ?? "N/A";
            string maxIterParam = txtMaxIterations?.Text ?? "N/A";
            string stopNoImproveParam = (chkWłączStopBezPoprawy != null && chkWłączStopBezPoprawy.Checked && txtIteracjeBezPoprawy != null)
                                      ? txtIteracjeBezPoprawy.Text
                                      : "N/A (wyłączone)";
            string restartParam = (chkEnableRestarts != null && chkEnableRestarts.Checked && txtRestartThreshold != null)
                                      ? txtRestartThreshold.Text
                                      : "N/A (wyłączone)";

            sb.AppendLine($"  Rozmiar listy Tabu: {tabuParam}");
            sb.AppendLine($"  Maksymalna liczba iteracji (planowana): {maxIterParam}");
            sb.AppendLine($"  Stop przy braku poprawy przez (iteracje): {stopNoImproveParam}");
            sb.AppendLine($"  Próg restartu (iteracje bez poprawy): {restartParam}");
            sb.AppendLine();

            sb.AppendLine("--- Instancja wejściowa ---");
            if (_instance != null)
            {
                if (_instance.D != null && _instance.D.Any())
                {
                    _instance.SortD();
                    sb.AppendLine($"Zbiór D (liczba unikalnych elementów: {_instance.D.Distinct().Count()}):");
                    sb.AppendLine($"  D = {{{string.Join(", ", _instance.D)}}}");
                }
                else
                {
                    sb.AppendLine("Brak danych wejściowych D.");
                }

                sb.AppendLine();

                if (_instance.P_OptimalOrKnownSource != null && _instance.P_OptimalOrKnownSource.Any())
                {
                    sb.AppendLine($"Rozwiązanie źródłowe P_source (m_source = {_instance.M_OptimalOrKnownSourceSize}):");
                    sb.AppendLine($"  P_source = {{{string.Join(", ", _instance.P_OptimalOrKnownSource.OrderBy(p => p))}}}");
                }
                else
                {
                    sb.AppendLine("Rozwiązanie źródłowe P_source: Brak");
                }
            }
            else
            {
                sb.AppendLine("Brak danych o instancji wejściowej.");
            }
            sb.AppendLine();

            sb.AppendLine("--- Analiza znalezionego rozwiązania ---");

            if (resultP != null && resultP.Any())
            {
                resultP.Sort();
                var eval = EvaluateSolution(resultP, _instance.D);

                sb.AppendLine($"Najlepsze znalezione P (m = {eval.m}):");
                sb.AppendLine($"  P = {{{string.Join(", ", resultP)}}}");
                sb.AppendLine();
                sb.AppendLine($"Liczba niepokrytych unikalnych d ∈ D: {eval.uncoveredD} / {(_instance.D?.Distinct().Count() ?? 0)}");
                sb.AppendLine();

                bool isAdmissible = eval.uncoveredD == 0;
                sb.AppendLine("1. Ocena dopuszczalności:");
                if (isAdmissible) { sb.AppendLine("  > Rozwiązanie JEST DOPUSZCZALNE (pokrywa 100% wymaganych odległości)."); } else { double coveragePercentage = 100.0 * ((_instance.D?.Distinct().Count() ?? 0) - eval.uncoveredD) / (_instance.D?.Distinct().Count() ?? 1); sb.AppendLine($"  > Rozwiązanie NIE JEST DOPUSZCZALNE (pokrywa {coveragePercentage:F2}% wymaganych odległości)."); }
                sb.AppendLine();

                sb.AppendLine("2. Porównanie z rozwiązaniem wejściowym (P_source):");
                if (_instance.P_OptimalOrKnownSource != null && _instance.P_OptimalOrKnownSource.Any())
                {
                    int m_source = _instance.M_OptimalOrKnownSourceSize;
                    var sourceEval = EvaluateSolution(_instance.P_OptimalOrKnownSource, _instance.D);
                    bool isSourceAdmissible = sourceEval.uncoveredD == 0;
                    if (!isSourceAdmissible) { sb.AppendLine($"  Uwaga: Wejściowe P_source NIE JEST dopuszczalne dla tej instancji D (nie pokrywa {sourceEval.uncoveredD} odległości). Porównanie jakości jest tylko informacyjne."); }
                    if (isAdmissible) { if (eval.m < m_source) { double improvement = 100.0 * (double)(m_source - eval.m) / m_source; sb.AppendLine($"  > Jakość: LEPSZE NIŻ P_source. Znalezione rozwiązanie jest o {m_source - eval.m} ({improvement:F2}%) mniejsze."); } else if (eval.m == m_source) { sb.AppendLine("  > Jakość: RÓWNA P_source. Znaleziono rozwiązanie o tym samym rozmiarze."); if (new HashSet<int>(resultP).SetEquals(_instance.P_OptimalOrKnownSource)) { sb.AppendLine("    (Jest to dokładnie to samo rozwiązanie co P_source)"); } } else { double overhead = 100.0 * (double)(eval.m - m_source) / m_source; sb.AppendLine($"  > Jakość: GORSZE NIŻ P_source. Znalezione rozwiązanie jest o {eval.m - m_source} ({overhead:F2}%) większe."); } } else { sb.AppendLine("  > Jakość: Trudno porównać, ponieważ znalezione rozwiązanie nie jest dopuszczalne."); }
                }
                else { sb.AppendLine("  > Brak danych wejściowych P_source do porównania."); }
                sb.AppendLine();
            
            }

            using (ResultsForm resultsForm = new ResultsForm(sb.ToString()))
            {
                resultsForm.ShowDialog(this);
            }
        }

        private void txtTabuListSize_TextChanged(object sender, EventArgs e)
        {

        }
    }
}