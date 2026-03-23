using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSmnia
{
    /// <summary>
    /// Provides application-wide configuration values, including the application name and build version.
    /// </summary>
    /// <remarks>The static members of this class expose configuration information that can be used throughout
    /// the application for display, diagnostics, or logging. All members are read-only and initialized at application
    /// startup.</remarks>
    public class Config
    {
        /// <summary>
        /// Gets the name of the currently executing assembly.
        /// </summary>
        public readonly static string AppName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        /// <summary>
        /// Gets the build version of the application as specified in the application configuration settings.
        /// </summary>
        /// <remarks>The build version is retrieved from the application configuration using the key
        /// "BuildVersion". This value is intended to identify the specific build of the application and may be used for
        /// display, diagnostics, or logging purposes.</remarks>
        public readonly static string BuildVersion = new AppSettingsReader().GetValue("BuildVersion", typeof(string)).ToString();
    }
}
