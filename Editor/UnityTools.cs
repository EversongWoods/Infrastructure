using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using UnityEditor;
using UnityEditor.Animations;

using UnityEditorInternal;

using UnityEngine;

public static class UnityEditorTools
{
    [MenuItem("Tools/Scene/Add All Scenes to BuidSetting")]
    public static void AddAllScenesToBuildSetting()
    {
        var scenesGUIDs = AssetDatabase.FindAssets("t:Scene");
        var sceneInfos = new EditorBuildSettingsScene[scenesGUIDs.Length];
        for (var i = 0; i < scenesGUIDs.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(scenesGUIDs[i]);
            sceneInfos[i] = new EditorBuildSettingsScene(path, true);
        }
        EditorBuildSettings.scenes = sceneInfos;
    }

    private struct SceneInfo { public string name, path; }

    [MenuItem("Tools/Scene/Generate Scenes Script")]
    public static void GeneratorSceneScript()
    {
        var scenes = AssetDatabase.FindAssets("t:Scene");
        var sceneInfos = new SceneInfo[scenes.Length];
        for (var i = 0; i < scenes.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(scenes[i]);
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            sceneInfos[i] = new SceneInfo() { name = scene.name, path = path };
        }

        var copyPath = EditorUtility.SaveFilePanel("Save Script", Path.Combine(Application.dataPath, "Sources"), "Scenes", "cs");
        if (string.IsNullOrEmpty(copyPath)) return;
        using (StreamWriter outfile = new StreamWriter(copyPath))
        {
            outfile.WriteLine("using System.Collections.Generic;");
            outfile.WriteLine("");
            outfile.WriteLine(string.Format("public static class Scenes"));
            outfile.WriteLine("{");
            outfile.WriteLine("    public static readonly Dictionary<string,string> ScenePaths = new Dictionary<string,string>()");
            outfile.WriteLine("    {");
            for (var i = 0; i < sceneInfos.Length; i++)
            {
                var name = sceneInfos[i].name;
                if (string.IsNullOrEmpty(name)) continue;
                outfile.WriteLine("         {2} \"{0}\",\"{1}\" {3},", name.ToCodeSymbol(), sceneInfos[i].path, "{", "}");
            }
            outfile.WriteLine("    };");
            outfile.WriteLine("");
            for (var i = 0; i < sceneInfos.Length; i++)
            {
                var name = sceneInfos[i].name;
                if (string.IsNullOrEmpty(name)) continue;
                outfile.WriteLine("    public const string {0} = \"{1}\";", name.ToCodeSymbol(), sceneInfos[i].name);
            }
            outfile.WriteLine("}");
        }
        Debug.Log("Creating Classfile: " + copyPath);
        AssetDatabase.Refresh(ImportAssetOptions.Default);
    }

    [MenuItem("Tools/Animation/Generate Select Animator StringToHash Script")]
    public static void GenerateSelectionAnimatorStates()
    {
        GenerateStringToHash(Selection.objects);
    }

    [MenuItem("Tools/Animation/Generate All Animator StringToHash Script")]
    public static void GenerateAllAnimatorStates()
    {
        var guids = AssetDatabase.FindAssets("t:AnimatorController");
        var assets = new UnityEngine.Object[guids.Length];
        for (var i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            assets[i] = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
        }
        GenerateStringToHash(assets);
    }

    private static void GenerateStringToHash(IEnumerable<UnityEngine.Object> assets)
    {
        var paramaterNames = new HashSet<string>();

        foreach (var r in assets)
        {
            var animator = r as UnityEditor.Animations.AnimatorController;
            if (!animator) return;
            var parameters = animator.parameters;
            Array.ForEach(parameters, p =>
            {
                paramaterNames.Add(p.name);
                Debug.LogFormat("Name:<color=yellow>{0}</color>,NameHash:{1}", p.name, p.nameHash);
            });
        }

        if (paramaterNames.Count <= 0) return;

        var copyPath = EditorUtility.SaveFilePanel("Save Script", Path.Combine(Application.dataPath, "Sources"), "AnimatorS2H", "cs");
        if (string.IsNullOrEmpty(copyPath)) return;
        var fileInfo = new FileInfo(copyPath);
        using (StreamWriter outfile = new StreamWriter(copyPath))
        {
            outfile.WriteLine("using UnityEngine;");
            outfile.WriteLine("");
            outfile.WriteLine("public static class {0}", fileInfo.Name.Replace(fileInfo.Extension, ""));
            outfile.WriteLine("{");
            foreach (var name in paramaterNames)
            {
                if (string.IsNullOrEmpty(name)) continue;
                outfile.WriteLine("     public static readonly int {0} = Animator.StringToHash(\"{1}\");", name.ToCodeSymbol(), name);
            }
            outfile.WriteLine("}");
        }
        Debug.Log("Creating Classfile: " + copyPath);
        AssetDatabase.Refresh();
    }

    private static void Print(AnimatorStateMachine stm)
    {
        Array.ForEach(stm.states, s => Debug.LogFormat("StateName:<color=cyan>{0}</color>,NameHash:{1}", s.state.name, s.state.nameHash));
        if (stm.stateMachines.Length > 0)
            Array.ForEach(stm.stateMachines, sms => Print(sms.stateMachine));
    }

    [MenuItem("Tools/Code/Output Code Text")]
    public static void GenerateCodeText()
    {
        var sb = new StringBuilder();
        var folderPath = EditorUtility.OpenFolderPanel("Find Files", "", "");
        var scripts = AssetDatabase.FindAssets("t:Script", new string[] { FileUtil.GetProjectRelativePath(folderPath) });
        foreach (var script in scripts)
        {
            var path = AssetDatabase.GUIDToAssetPath(script);
            var mono = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            sb.AppendLine("--------------COPYRIGHT--------------");
            using (var stream = new MemoryStream(mono.bytes))
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var trimed = line.TrimStart(' ');
                    if (trimed.Length > 2 && trimed.Substring(0, 2).Equals("//")) continue;
                    sb.AppendLine(line);
                }
            }
        }
        var savePath = EditorUtility.SaveFilePanel("Save File", Application.dataPath, "Code", "txt");
        File.WriteAllText(savePath, sb.ToString());
    }

    [MenuItem("Tools/Code/Statistics")]
    public static void Analysis()
    {
        var codeCount = 0;
        var folderPath = EditorUtility.OpenFolderPanel("Find Files", "", "");
        var scripts = AssetDatabase.FindAssets("t:Script", new string[] { FileUtil.GetProjectRelativePath(folderPath) });
        foreach (var script in scripts)
        {
            var path = AssetDatabase.GUIDToAssetPath(script);
            var mono = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            codeCount += mono.text.Count(t => t == '\n');
        }
        Debug.Log($"Code line count={codeCount}");
    }

    [MenuItem("Tools/Tag/Generate Tag Script")]
    public static void GenerateTagScript()
    {
        var tags = InternalEditorUtility.tags;
        var copyPath = EditorUtility.SaveFilePanel("Save Script", Path.Combine(Application.dataPath, "Sources"), "UnityTags", "cs");
        if (string.IsNullOrEmpty(copyPath)) return;
        var fileInfo = new FileInfo(copyPath);
        using (StreamWriter outfile = new StreamWriter(copyPath))
        {
            outfile.WriteLine("");
            outfile.WriteLine("public static class {0}", fileInfo.Name.Replace(fileInfo.Extension, ""));
            outfile.WriteLine("{");
            for (var i = 0; i < tags.Length; i++)
                outfile.WriteLine("     public const string {0} = \"{1}\";", tags[i].ToCodeSymbol(), tags[i]);
            outfile.WriteLine("}");
        }
        Debug.Log("Creating Classfile: " + copyPath);
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/Files/NameToLower")]
    public static void NormalizeFilesName()
    {
        var path = EditorUtility.OpenFolderPanel("", Application.dataPath, "*.*");
        var files = Directory.GetFiles(path);
        var backupPath = Path.Combine(path, "backup");

        if (!Directory.Exists(backupPath))
            FileUtil.CopyFileOrDirectory(path, backupPath);

        foreach (var filePath in files)
        {
            var fileInfo = new FileInfo(filePath);
            var origine = Path.Combine(backupPath, fileInfo.Name);
            if (!File.Exists(origine)) continue;
            var newPath = Path.Combine(path, fileInfo.Name.ToLower());
            FileUtil.DeleteFileOrDirectory(filePath);
            FileUtil.ReplaceFile(origine, newPath);
        }

        AssetDatabase.Refresh();
    }
}