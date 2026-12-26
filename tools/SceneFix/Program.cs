using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Linq;

// Unity strips Scene.name and Scene.buildIndex in this player.
// Skip optional scene notifications but retain MelonLoader's update dispatcher.
using var module = ModuleDefinition.ReadModule(args[0]);
var handler = module.Types.Single(t => t.Name == "SceneHandler");
foreach (var name in new[]{"OnSceneLoad", "OnSceneUnload"}) {
    var body = handler.Methods.Single(m => m.Name == name).Body;
    var start = name == "OnSceneUnload" ? 0 : body.Instructions.IndexOf(
        body.Instructions.Single(i => i.Operand is MethodReference m && m.Name == "Create")) + 1;
    body.Instructions[start].OpCode = OpCodes.Ret;
    body.Instructions[start].Operand = null;
    while (body.Instructions.Count > start+1) body.Instructions.RemoveAt(start+1);
}
module.Write(args[1]);
