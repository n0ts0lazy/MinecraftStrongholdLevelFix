using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace MinecraftStrongholdLevelFix.Patcher;

public static class ValuableVolumeVisualizerPatcher
{
	public static IEnumerable<string> TargetDLLs { get; } = new string[1] { "Assembly-CSharp.dll" };

	public static void Patch(AssemblyDefinition assembly)
	{
		ModuleDefinition mainModule = assembly.MainModule;
		if (mainModule.GetType("ValuableVolumeVisualizer") == null)
		{
			AssemblyNameReference scope = mainModule.AssemblyReferences.First((AssemblyNameReference reference) => reference.Name == "UnityEngine.CoreModule");
			TypeReference typeReference = new TypeReference("UnityEngine", "MonoBehaviour", mainModule, scope);
			TypeDefinition typeDefinition = new TypeDefinition(string.Empty, "ValuableVolumeVisualizer", TypeAttributes.Public | TypeAttributes.BeforeFieldInit, typeReference);
			MethodDefinition methodDefinition = new MethodDefinition(".ctor", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, mainModule.TypeSystem.Void);
			MethodReference method = new MethodReference(".ctor", mainModule.TypeSystem.Void, typeReference)
			{
				HasThis = true
			};
			methodDefinition.Body.GetILProcessor().Append(Instruction.Create(OpCodes.Ldarg_0));
			methodDefinition.Body.GetILProcessor().Append(Instruction.Create(OpCodes.Call, method));
			methodDefinition.Body.GetILProcessor().Append(Instruction.Create(OpCodes.Ret));
			typeDefinition.Methods.Add(methodDefinition);
			mainModule.Types.Add(typeDefinition);
		}
	}
}
