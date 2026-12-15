using System;
using System.IO;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.TestRunner;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.TestTools;

[assembly: TestPlayerBuildModifier(typeof(EnglishAdventure.Tests.WindowsFoundationBuild))]
[assembly: PostBuildCleanup(typeof(EnglishAdventure.Tests.WindowsFoundationBuild))]
#else
[assembly: TestRunCallback(typeof(EnglishAdventure.Tests.WindowsFoundationPlayer))]
#endif

namespace EnglishAdventure.Tests
{
    public sealed class WindowsFoundationPlayer : ITestRunCallback
    {
        internal const string Product = "English Adventure World Phase 1 QA";

        internal static string Stage
        {
            get
            {
                if (Application.isEditor) return null;
                string stage = Environment.GetEnvironmentVariable("ENGLISH_FOUNDATION_STAGE");
                if (stage == null) return null;
                if (Application.productName != Product || (stage != "save" && stage != "resume" && stage != "completed"))
                    throw new InvalidOperationException("Windows acceptance requires the isolated QA player and a valid stage.");
                return stage;
            }
        }

        public void RunStarted(ITest testsToRun) { }
        public void TestStarted(ITest test) { }
        public void TestFinished(ITestResult result) { }

        public void RunFinished(ITestResult result)
        {
            if (Stage == null) return;
            string path = Environment.GetEnvironmentVariable("ENGLISH_FOUNDATION_RESULTS");
            File.WriteAllText(path, result.ToXml(true).OuterXml);
            Application.Quit(result.FailCount == 0 && result.PassCount > 0 ? 0 : 1);
        }
    }

#if UNITY_EDITOR
    public sealed class WindowsFoundationBuild : ITestPlayerBuildModifier, IPostBuildCleanup
    {
        private static string originalProduct;

        public BuildPlayerOptions ModifyOptions(BuildPlayerOptions options)
        {
            string path = Environment.GetEnvironmentVariable("ENGLISH_FOUNDATION_PLAYER");
            if (string.IsNullOrEmpty(path) || options.target != BuildTarget.StandaloneWindows64)
                return options;

            originalProduct = PlayerSettings.productName;
            PlayerSettings.productName = WindowsFoundationPlayer.Product;
            options.locationPathName = path;
            options.options &= ~(BuildOptions.AutoRunPlayer | BuildOptions.ConnectToHost | BuildOptions.WaitForPlayerConnection);
            return options;
        }

        public void Cleanup()
        {
            if (originalProduct == null) return;
            PlayerSettings.productName = originalProduct;
            originalProduct = null;
        }
    }
#endif
}
