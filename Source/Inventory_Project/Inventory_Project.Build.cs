// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Inventory_Project : ModuleRules
{
	public Inventory_Project(ReadOnlyTargetRules Target) : base(Target)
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
			"Inventory_Project",
			"Inventory_Project/Variant_Platforming",
			"Inventory_Project/Variant_Platforming/Animation",
			"Inventory_Project/Variant_Combat",
			"Inventory_Project/Variant_Combat/AI",
			"Inventory_Project/Variant_Combat/Animation",
			"Inventory_Project/Variant_Combat/Gameplay",
			"Inventory_Project/Variant_Combat/Interfaces",
			"Inventory_Project/Variant_Combat/UI",
			"Inventory_Project/Variant_SideScrolling",
			"Inventory_Project/Variant_SideScrolling/AI",
			"Inventory_Project/Variant_SideScrolling/Gameplay",
			"Inventory_Project/Variant_SideScrolling/Interfaces",
			"Inventory_Project/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
