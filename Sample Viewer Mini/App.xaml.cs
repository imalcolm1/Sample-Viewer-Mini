using System.Configuration;
using System.Data;
using System.Windows;
using Esri.ArcGISRuntime;
using Esri.ArcGISRuntime.Http;
using Esri.ArcGISRuntime.Security;

namespace SampleViewerMini
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                // Initialize the ArcGIS Maps SDK runtime before any components are created.
                ArcGISRuntimeEnvironment.Initialize(config => config
                  .UseLicense("nativeadvanced,3000,rud549870138,21-oct-2026,TRBXY4SZGBJ7ZR8PR000")
                  .UseApiKey("AAPTxy8BH1VEsoebNVZXo8HurAQpg-_VAY6j9AK7mt9xsizkAxgw0Bq0zty22hAqlOVRkQQ4VcW6-kjNRHfzVHhuarb1zWwYWHxCvjeF-ElNGlDfmcb45Ms3PWSAt9ROnR74AIBNF3ZCRWCjA_E-ekpTyB3i3AaME1HgrjeJAL4fFByUX4dco6NlvpV0Q_xXdghgw3_4_x6GZm8fIKBOp4JPQSTDI7_-hXMqfy6uWpjvogAiQD9n5aJR1GOc8IbLJ-KeAT1_AOx0jzJC")
                  .ConfigureAuthentication(auth => auth
                    .UseDefaultChallengeHandler()
                   )
                );

                ArcGISRuntimeEnvironment.EnableTimestampOffsetSupport = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ArcGIS Maps SDK runtime initialization failed.");
                this.Shutdown();
            }
        }
    }
}
