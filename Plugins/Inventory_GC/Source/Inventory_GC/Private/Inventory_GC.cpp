// Copyright Epic Games, Inc. All Rights Reserved.

#include "Inventory_GC.h"

#define LOCTEXT_NAMESPACE "FInventory_GCModule"

// Adding a log channel to be used across the Plugin - Named LogInventory
DEFINE_LOG_CATEGORY(LogInventory);

void FInventory_GCModule::StartupModule()
{
	// This code will execute after your module is loaded into memory; the exact timing is specified in the .uplugin file per-module
}

void FInventory_GCModule::ShutdownModule()
{
	// This function may be called during shutdown to clean up your module.  For modules that support dynamic reloading,
	// we call this function before unloading the module.
}

#undef LOCTEXT_NAMESPACE
	
IMPLEMENT_MODULE(FInventory_GCModule, Inventory_GC)