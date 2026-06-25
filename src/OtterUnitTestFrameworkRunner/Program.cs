using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OtterUnitTestFramework.Public;
using OtterUnitTestFrameworkRunner.Test;

namespace OtterUnitTestFrameworkRunner
{
    /// <summary>
    /// Class that runs the Simple Unit Test Framework.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            //create the framework object
            OtterUnitTestFrameworkApplication framework = OtterUnitTestFrameworkApplication.GetInstance();
            //register test(s)
            framework.TestRegistration.RegisterTest(new TestCase());
            framework.TestRegistration.RegisterTest(new SecondTestCase());
            framework.TestRegistration.RegisterTest(new ThirdTestCase());
            //execute application
            framework.ExecuteApplication();
        }
    }
}