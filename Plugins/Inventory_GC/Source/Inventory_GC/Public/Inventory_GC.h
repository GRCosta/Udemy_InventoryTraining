// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "Modules/ModuleManager.h"

// Adding a log channel to be used across the Plugin - Named LogInventory
DECLARE_LOG_CATEGORY_EXTERN(LogInventory, Log, All);


class FInventory_GCModule : public IModuleInterface
{
public:

	/** IModuleInterface implementation */
	virtual void StartupModule() override;
	virtual void ShutdownModule() override;
};
