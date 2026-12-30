#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public static class SkeletonGameCenterBuild
{
    [PostProcessBuild(100)]
    public static void Configure(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;
        var file = PBXProject.GetPBXProjectPath(path);
        var project = new PBXProject();
        project.ReadFromFile(file);
        project.AddFrameworkToProject(project.GetUnityFrameworkTargetGuid(), "GameKit.framework", false);
        project.WriteToFile(file);
        var main = project.GetUnityMainTargetGuid();
        var entitlements = project.GetBuildPropertyForAnyConfig(main, "CODE_SIGN_ENTITLEMENTS");
        if (string.IsNullOrEmpty(entitlements)) entitlements = "Skeleton.entitlements";
        var capabilities = new ProjectCapabilityManager(file, entitlements, null, main);
        capabilities.AddGameCenter();
        capabilities.WriteToFile();
    }
}
#endif
