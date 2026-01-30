using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using StackTraceVisioMaui.Algorithms.Base;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.ViewModels
{
    public class AlgorithmViewModel : INotifyPropertyChanged
    {
        private readonly IAlgorithm _algorithm;
        private List<TraceStep> _trace = new();
        private int _currentStepIndex;
        private bool _isPlaying;
        private int _speed = 50; // Range 1-100
        private TraceStep? _currentStep;
        private CancellationTokenSource? _playCts;
        private ObservableCollection<CodeLineViewModel> _codeLines = new();

        private string _customInput = "";
        public string CustomInput
        {
            get => _customInput;
            set
            {
                _customInput = value;
                OnPropertyChanged();
            }
        }

        private bool _isDescriptionVisible = false;
        public bool IsDescriptionVisible
        {
            get => _isDescriptionVisible;
            set
            {
                _isDescriptionVisible = value;
                OnPropertyChanged();
            }
        }

        public ICommand RunCommand { get; }
        public ICommand SpaceKeyCommand { get; }
        public ICommand LeftKeyCommand { get; }
        public ICommand RightKeyCommand { get; }
        public ICommand ToggleDescriptionCommand { get; }

        public AlgorithmViewModel(IAlgorithm algorithm)
        {
            _algorithm = algorithm;
            _playCts = new CancellationTokenSource();

            PlayToggleCommand = new Command(TogglePlay);
            StepForwardCommand = new Command(StepForward);
            StepBackwardCommand = new Command(StepBackward);
            ResetCommand = new Command(Reset);
            RunCommand = new Command(RunCustomInput);
            ToggleDescriptionCommand = new Command(() => IsDescriptionVisible = !IsDescriptionVisible);
            
            SpaceKeyCommand = PlayToggleCommand;
            LeftKeyCommand = StepBackwardCommand;
            RightKeyCommand = StepForwardCommand;

            var defaultInput = algorithm.GenerateDefaultInput();
            _trace = algorithm.GenerateTrace(defaultInput);
            InitializeCodeLines();

            _currentStepIndex = 0;
            CurrentStep = _trace.Count > 0 ? _trace[0] : null;
        }

        private void RunCustomInput()
        {
            StopPlayback();
            if (string.IsNullOrWhiteSpace(CustomInput)) return;

            try
            {
                object input;
                if (CustomInput.Contains(","))
                {
                    input = CustomInput.Split(',').Select(s => int.Parse(s.Trim())).ToArray();
                }
                else
                {
                    input = int.Parse(CustomInput);
                }

                _trace = _algorithm.GenerateTrace(input);
                _currentStepIndex = 0;
                CurrentStep = _trace.Count > 0 ? _trace[0] : null;
            }
            catch (FormatException)
            {
                Console.WriteLine($"Invalid input format: {CustomInput}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating trace: {ex.Message}");
            }
        }


        public IAlgorithm Algorithm => _algorithm;

        public TraceStep? CurrentStep
        {
            get => _currentStep;
            private set
            {
                _currentStep = value;
                UpdateLineHighlights();
                OnPropertyChanged();
                OnPropertyChanged(nameof(Progress));
            }
        }

        public ObservableCollection<CodeLineViewModel> CodeLines => _codeLines;

        private void InitializeCodeLines()
        {
            var code = _algorithm.Code.ContainsKey("csharp") ? _algorithm.Code["csharp"] : "";
            var lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            _codeLines.Clear();
            for (int i = 0; i < lines.Length; i++)
            {
                _codeLines.Add(new CodeLineViewModel { Number = i + 1, Content = lines[i] });
            }
        }

        private void UpdateLineHighlights()
        {
            var highlights = CurrentStep?.LineHighlights ?? new List<int>();
            for (int i = 0; i < _codeLines.Count; i++)
            {
                _codeLines[i].IsHighlighted = highlights.Contains(i);
            }
        }

        public int CurrentStepIndex
        {
            get => _currentStepIndex;
            set
            {
                if (_currentStepIndex != value && value >= 0 && value < _trace.Count)
                {
                    _currentStepIndex = value;
                    CurrentStep = _trace[_currentStepIndex];
                    OnPropertyChanged();
                }
            }
        }

        public double Progress => _trace.Count > 1 ? (double)_currentStepIndex / (_trace.Count - 1) : 0;

        public bool IsPlaying
        {
            get => _isPlaying;
            set 
            { 
                if (_isPlaying != value)
                {
                    _isPlaying = value; 
                    OnPropertyChanged(); 
                }
            }
        }

        public int Speed
        {
            get => _speed;
            set { _speed = value; OnPropertyChanged(); }
        }

        private int DelayMs => Math.Max(50, 1050 - (_speed * 10));

        public ICommand PlayToggleCommand { get; }
        public ICommand StepForwardCommand { get; }
        public ICommand StepBackwardCommand { get; }
        public ICommand ResetCommand { get; }

        public void Reset()
        {
            StopPlayback();
            var input = _algorithm.GenerateDefaultInput();
            _trace = _algorithm.GenerateTrace(input);
            _currentStepIndex = 0;
            CurrentStep = _trace.Count > 0 ? _trace[0] : null;
        }

        private void TogglePlay()
        {
            if (IsPlaying)
            {
                StopPlayback();
            }
            else
            {
                StartPlayback();
            }
        }

        private void StartPlayback()
        {
            if (_currentStepIndex >= _trace.Count - 1)
            {
                CurrentStepIndex = 0;
            }

            IsPlaying = true;
            _playCts = new CancellationTokenSource();
            var token = _playCts.Token;

            Task.Run(async () =>
            {
                try
                {
                    while (!token.IsCancellationRequested && _currentStepIndex < _trace.Count - 1)
                    {
                        await Task.Delay(DelayMs, token);
                        
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (!token.IsCancellationRequested)
                                StepForward();
                        });
                    }
                }
                catch (OperationCanceledException) { }
                finally
                {
                    MainThread.BeginInvokeOnMainThread(() => IsPlaying = false);
                }
            }, token);
        }

        private void StopPlayback()
        {
            IsPlaying = false;
            _playCts?.Cancel();
            _playCts = null;
        }

        private void StepForward()
        {
            if (_currentStepIndex < _trace.Count - 1)
            {
                CurrentStepIndex++;
            }
            else
            {
                IsPlaying = false;
            }
        }

        private void StepBackward()
        {
            StopPlayback();
            if (_currentStepIndex > 0)
            {
                CurrentStepIndex--;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class CodeLineViewModel : INotifyPropertyChanged
    {
        private bool _isHighlighted;
        public int Number { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsHighlighted
        {
            get => _isHighlighted;
            set { _isHighlighted = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}