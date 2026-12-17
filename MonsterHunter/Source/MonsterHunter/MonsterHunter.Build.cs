// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class MonsterHunter : ModuleRules
{
	public MonsterHunter(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"MonsterHunter",
			"MonsterHunter/Variant_Horror",
			"MonsterHunter/Variant_Horror/UI",
			"MonsterHunter/Variant_Shooter",
			"MonsterHunter/Variant_Shooter/AI",
			"MonsterHunter/Variant_Shooter/UI",
			"MonsterHunter/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
