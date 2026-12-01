using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace MinecraftStrongholdLevelFix.Patcher;

public static class ValuableVolumeVisualizerPatcher
{
    public static IEnumerable<string> TargetDLLs { get; } = new[] { "Assembly-CSharp.dll" };

    public static void Patch(AssemblyDefinition assembly)
    {
        ModuleDefinition module = assembly.MainModule;
        if (module.GetType("ValuableVolumeVisualizer") != null)
        {
            return;
        }

        AssemblyNameReference unityCore = module.AssemblyReferences
            .First(reference => reference.Name == "UnityEngine.CoreModule");
        TypeReference monoBehaviour = new("UnityEngine", "MonoBehaviour", module, unityCore);
        TypeDefinition shim = new(string.Empty, "ValuableVolumeVisualizer",
            TypeAttributes.Public | TypeAttributes.BeforeFieldInit, monoBehaviour);
        MethodDefinition constructor = new(".ctor",
            MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
            module.TypeSystem.Void);
        MethodReference baseConstructor = new(".ctor", module.TypeSystem.Void, monoBehaviour)
        {
            HasThis = true
        };
        ILProcessor il = constructor.Body.GetILProcessor();
        il.Append(Instruction.Create(OpCodes.Ldarg_0));
        il.Append(Instruction.Create(OpCodes.Call, baseConstructor));
        il.Append(Instruction.Create(OpCodes.Ret));
        shim.Methods.Add(constructor);
        module.Types.Add(shim);
    }
}
