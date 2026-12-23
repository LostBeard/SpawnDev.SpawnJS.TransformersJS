namespace SpawnDev.SpawnJS.TransformersJS
{
    /// <summary>
    /// Wraps user callbacks that Javascript calls. An exception that leaves a .NET callback ends the WebAssembly runtime, so one bad
    /// line in a progress handler would take the whole app down. The guard reports the exception on the browser console instead.
    /// </summary>
    internal static class CallbackGuard
    {
        public static Action Wrap(Action callback, string name) => () =>
        {
            try { callback(); }
            catch (Exception ex) { Report(ex, name); }
        };

        public static Action<T> Wrap<T>(Action<T> callback, string name) => arg =>
        {
            try { callback(arg); }
            catch (Exception ex) { Report(ex, name); }
        };

        static void Report(Exception ex, string name) => SpawnJSRuntime.Instance.LogError($"SpawnDev.SpawnJS.TransformersJS: the {name} callback threw an exception.", ex.ToString());
    }
}
