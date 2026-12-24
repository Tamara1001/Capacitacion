using LotoSim.Core;

namespace LotoSim.Interaction
{
    /// <summary>Hay algo abierto que pide una respuesta: no se camina, no se mira ni se interactúa.</summary>
    public static class Modal
    {
        public static bool IsOpen => DialogueSession.IsOpen || FormSession.IsOpen || DangerCut.IsOpen;

        /// <summary>Cierra lo que esté abierto, sin responder.</summary>
        public static void Close()
        {
            DialogueSession.Close();
            FormSession.Close();
            DangerCut.Dismiss();
        }
    }
}
