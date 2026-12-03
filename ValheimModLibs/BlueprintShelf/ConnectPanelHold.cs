using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace BlueprintShelf;

/// <summary>
/// The game's F2 panels kept as they were for a frame in which a mod takes F2 for itself: remember before the private
/// <c>ConnectPanel.Update</c>, put back after it. The roots are found by reflection, once: every instance field of
/// <c>ConnectPanel</c> holding a GameObject or a component whose name ends in "root". Up to 1.0.29 that was the one
/// <c>m_root</c>; from 1.0.30 it is <c>m_connectRoot</c> and <c>m_performanceRoot</c>, which F2 cycles through. Reading
/// <c>m_root</c> directly threw in every frame's Update once the game renamed it, and the throw kept the game's own
/// Update from running (GitHub #46); found by name and type, a renamed root is held under its new name or not at all.
/// </summary>
public static class ConnectPanelHold
{
	private static FieldInfo[]? roots;

	/// <summary>The game's panel has roots to hold; without them a mod should not patch its Update at all.</summary>
	public static bool Found => Roots().Length > 0;

	/// <summary>Each root's shown state now, for <see cref="Restore"/>; null when there is nothing to hold.</summary>
	public static bool[]? Remember(ConnectPanel panel)
	{
		FieldInfo[] fields = Roots();
		if (panel == null || fields.Length == 0)
		{
			return null;
		}
		bool[] shown = new bool[fields.Length];
		for (int i = 0; i < fields.Length; i++)
		{
			GameObject? root = RootOf(panel, fields[i]);
			shown[i] = root != null && root.activeSelf;
		}
		return shown;
	}

	/// <summary>Every root shown or hidden again as <see cref="Remember"/> found it; nothing for a null state.</summary>
	public static void Restore(ConnectPanel panel, bool[]? shown)
	{
		FieldInfo[] fields = Roots();
		if (panel == null || shown == null || shown.Length != fields.Length)
		{
			return;
		}
		for (int i = 0; i < fields.Length; i++)
		{
			GameObject? root = RootOf(panel, fields[i]);
			if (root != null && root.activeSelf != shown[i])
			{
				root.SetActive(shown[i]);
			}
		}
	}

	private static FieldInfo[] Roots() => roots ??= FindRoots();

	private static FieldInfo[] FindRoots()
	{
		List<FieldInfo> found = new();
		foreach (FieldInfo field in AccessTools.GetDeclaredFields(typeof(ConnectPanel)))
		{
			if (!field.IsStatic && field.Name.EndsWith("root", StringComparison.OrdinalIgnoreCase) && HoldsObject(field.FieldType))
			{
				found.Add(field);
			}
		}
		return found.ToArray();
	}

	private static bool HoldsObject(Type type) => type == typeof(GameObject) || typeof(Component).IsAssignableFrom(type);

	/// <summary>The root's GameObject; null when unset or destroyed (Unity's own null test, not the C# one).</summary>
	private static GameObject? RootOf(ConnectPanel panel, FieldInfo field)
	{
		object value = field.GetValue(panel);
		if (value is Component part)
		{
			return part != null ? part.gameObject : null;
		}
		GameObject? root = value as GameObject;
		return root != null ? root : null;
	}
}
