namespace MauiGameLibrary.Configuration
{
    //   
    public class ApplicationSettings
    {
        public string ServerName { get; set; }
        public int Port { get; set; }
        public string BaseRoute { get; set; }

        public string ServiceUrl { get; set; }

        public ApplicationSettings()
        {
            ServerName = "localhost";

#if DEBUG

            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                //Device is running on Android Emulator
                ServerName = "10.0.2.2";
            }
            

#endif
            Port = 7201;
            BaseRoute = $"api/";
            ServiceUrl = $"https://{ServerName}:{Port}/{BaseRoute}";
        }

    }
}
