using System.Diagnostics;

namespace SpawnDev.SpawnJS.TransformersJS.Demo.Demos
{
    public enum DemoState { Idle, Loading, Running, Done, Failed }

    /// <summary>
    /// What a demo is doing: downloading its model, running it, or showing an error. <see cref="Changed"/> renders the page.
    /// </summary>
    public class DemoRun
    {
        long _lastRender;

        public DemoState State { get; private set; }
        public bool Busy => State is DemoState.Loading or DemoState.Running;
        public double Loaded { get; private set; }
        public double Total { get; private set; }
        public TimeSpan RunTime { get; private set; }
        public string? Error { get; private set; }

        /// <summary>Where the model runs, one of <see cref="Device"/>.</summary>
        public string? RunsOn { get; set; }

        /// <summary>Moves the demo to another <see cref="Device"/>. Null when there is no choice.</summary>
        public Func<string, Task>? SwitchDevice { get; set; }

        /// <summary>Finds a better message for an error, or returns null.</summary>
        public Func<string, Task<string?>>? Explain { get; set; }

        public event Action? Changed;

        /// <summary>Pass this as <see cref="PretrainedOptions.OnProgress"/>.</summary>
        public void OnProgress(ProgressInfo progress)
        {
            if (progress.Status != ProgressStatus.ProgressTotal) return;
            Loaded = progress.Loaded ?? 0;
            Total = progress.Total ?? 0;
            // there are hundreds of events a second when the model comes from the browser's cache
            var now = Environment.TickCount64;
            if (now - _lastRender < 80 && Loaded < Total) return;
            _lastRender = now;
            Changed?.Invoke();
        }

        /// <summary>Loads the model with <paramref name="load"/>, then runs <paramref name="run"/>. An error is kept for the page.</summary>
        public async Task Start(Func<Task> load, Func<Task> run)
        {
            if (Busy) return;
            Error = null;
            try
            {
                Set(DemoState.Loading);
                await load();
                Set(DemoState.Running);
                // one frame for the browser to show the new state before the model starts
                await Task.Delay(20);
                var time = Stopwatch.StartNew();
                await run();
                RunTime = time.Elapsed;
                Set(DemoState.Done);
            }
            catch (Exception ex)
            {
                var message = Error = ex.Message;
                Set(DemoState.Failed);
                if (Explain == null || await Explain(message) is not { } explanation) return;
                // it can take a while, and the visitor may have tried again
                if (State != DemoState.Failed || Error != message) return;
                Error = explanation;
                Changed?.Invoke();
            }
        }

        /// <summary>Forgets the last run.</summary>
        public void Reset()
        {
            Error = null;
            Loaded = Total = 0;
            Set(DemoState.Idle);
        }

        void Set(DemoState state)
        {
            State = state;
            Changed?.Invoke();
        }
    }
}
