using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    public static class TowerAuthoringBatch
    {
        public static void Execute()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use the Tower Authoring palette in the interactive editor.");
            TowerReport report;
            var output = TowerRecipeIO.OutputDir + "batch-report.json";
            string command = null;
            try
            {
                var options = ReadOptions();
                command = Get("-towerCommand");
                output = Get("-towerReport") ?? output;
                TowerRecipeIO.Scoped(output, TowerRecipeIO.OutputDir, ".json");
                var target = Get("-towerTarget");
                var svg = Get("-towerSvg");
                if (command == "build" && target == null) throw new ArgumentException("Build requires explicit -towerTarget.");
                if (command == "export" && svg == null) throw new ArgumentException("Export requires -towerSvg.");
                if (svg != null && command != "preview" && command != "export") throw new ArgumentException("-towerSvg is only valid for preview or export.");
                if (svg != null) TowerRecipeIO.Scoped(svg, TowerRecipeIO.OutputDir, ".svg");
                if (command == "describe" && (target != null || Get("-towerRecipe") != null || Get("-towerRevision") != null))
                    throw new ArgumentException("Describe does not take recipe, revision or target arguments.");
                report = TowerSectionService.Run(command, Get("-towerRecipe"), Get("-towerRevision"), target, svg);
                string Get(string key) => options.TryGetValue(key, out var value) ? value : null;
            }
            catch (Exception ex)
            {
                report = new TowerReport { command = command };
                report.Error("arguments", null, "command", ex.Message);
            }
            int status = report.ok ? 0 : 1;
            try { TowerRecipeIO.Output(output, ".json", TowerRecipeIO.Format(report)); }
            catch (Exception ex)
            {
                report.Error("report-write", null, "towerReport", ex.Message);
                status = 2;
            }
            Debug.Log(TowerRecipeIO.Format(report));
            EditorApplication.Exit(status);
        }

        static Dictionary<string, string> ReadOptions()
        {
            var supported = new HashSet<string>(StringComparer.Ordinal)
                { "-towerCommand", "-towerRecipe", "-towerRevision", "-towerTarget", "-towerReport", "-towerSvg" };
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                var key = args[i];
                if (!key.StartsWith("-tower", StringComparison.Ordinal)) continue;
                if (!supported.Contains(key) || i + 1 >= args.Length || args[i + 1].StartsWith("-", StringComparison.Ordinal) || !result.TryAdd(key, args[++i]))
                    throw new ArgumentException("Unknown, duplicate, or missing value for " + key);
            }
            return result;
        }
    }
}
