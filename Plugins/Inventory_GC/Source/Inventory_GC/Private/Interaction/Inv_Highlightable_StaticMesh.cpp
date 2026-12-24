// Fill out your copyright notice in the Description page of Project Settings.


#include "Interaction/Inv_Highlightable_StaticMesh.h"

void UInv_Highlightable_StaticMesh::Highlight_Implementation()
{
	SetOverlayMaterial(HighlightMaterial);
}

void UInv_Highlightable_StaticMesh::UnHighlight_Implementation()
{
	SetOverlayMaterial(nullptr);
}
