using System;
using UnityEngine;
using UnityEngine.UI;

namespace Tekly.Common.Ui
{
	/// <summary>
	/// Canvas.preWillRenderCanvases and Canvas.willRenderCanvases, kept subscribed across entering Play mode.
	///
	/// Unity 6000.6 clears both when entering Play mode. With domain reload off, a handler added to them
	/// directly is gone from then on, while whatever added it still thinks it is subscribed. These events are
	/// plain statics that Unity doesn't clear, and this class subscribes to Unity's again on Play mode entry,
	/// so a handler added here is added once.
	/// </summary>
	public static class CanvasEvents
	{
		private static Action s_preWillRender;
		private static Action s_willRender;
		private static bool s_hooked;

		// The registry WillRender was put behind. uGUI makes a new one on entering Play mode.
		private static CanvasUpdateRegistry s_registry;

		/// <summary>Every frame, before uGUI's canvas update and layout pass.</summary>
		public static event Action PreWillRender {
			add {
				Hook();
				s_preWillRender += value;
			}
			remove => s_preWillRender -= value;
		}

		/// <summary>Every frame, after uGUI has rebuilt layouts and meshes and before canvases render.</summary>
		public static event Action WillRender {
			add {
				Hook();
				s_willRender += value;
			}
			remove => s_willRender -= value;
		}

		private static void Hook()
		{
			if (s_hooked) {
				return;
			}

			s_hooked = true;
			Subscribe();
		}

		// Unity runs handlers in the order they were added and uGUI's rebuild is its registry's handler, so
		// the registry is made first. Removing first means a handler Unity didn't clear is never added twice.
		private static void Subscribe()
		{
			s_registry = CanvasUpdateRegistry.instance;

			Canvas.preWillRenderCanvases -= OnPreWillRender;
			Canvas.preWillRenderCanvases += OnPreWillRender;
			Canvas.willRenderCanvases -= OnWillRender;
			Canvas.willRenderCanvases += OnWillRender;
		}

		private static void OnPreWillRender()
		{
			s_preWillRender?.Invoke();
		}

		private static void OnWillRender()
		{
			// A registry made after this subscribed rebuilds after this frame's WillRender. Go behind it so
			// every frame from the next one on is in order.
			if (!ReferenceEquals(CanvasUpdateRegistry.instance, s_registry)) {
				Subscribe();
			}

			s_willRender?.Invoke();
		}

#if UNITY_EDITOR
		// Unity's clear runs as Play mode starts. Subscribing again here covers it running before
		// RuntimeInitializeOnLoad methods, and again one editor tick later covers it running after.
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		private static void SubscribeAgainAfterPlayModeEnter()
		{
			if (!s_hooked) {
				return;
			}

			Subscribe();
			UnityEditor.EditorApplication.delayCall += Subscribe;
		}
#endif
	}
}
