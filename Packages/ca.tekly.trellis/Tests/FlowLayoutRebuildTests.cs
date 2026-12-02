using System.Collections.Generic;
using NUnit.Framework;
using Tekly.Common.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Tekly.Trellis
{
	/// <summary>
	/// A FlowLayout under a plain LayoutItem is measured by a rebuild rooted above it, but not arranged:
	/// Unity measures through any ILayoutElement and only arranges through ILayoutControllers.
	/// </summary>
	[TestFixture]
	public class FlowLayoutRebuildTests
	{
		private const float TOLERANCE = 0.001f;
		private const float CHILD_WIDTH = 50f;
		private const float CHILD_HEIGHT = 21f;
		private const float INNER_WIDTH = 210f;
		private const int PER_LINE = 4;

		private RectTransform m_outer;
		private RectTransform m_inner;
		private FlowLayout m_innerLayout;
		private readonly List<GameObject> m_children = new List<GameObject>();

		[SetUp]
		public void SetUp()
		{
			m_outer = CreateRect("Outer", null);
			m_outer.gameObject.AddComponent<FlowLayout>();

			var middle = CreateRect("Middle", m_outer);
			middle.gameObject.AddComponent<LayoutItem>();

			m_inner = CreateRect("Inner", middle);
			m_inner.sizeDelta = new Vector2(INNER_WIDTH, 100f);

			m_innerLayout = m_inner.gameObject.AddComponent<FlowLayout>();
			m_innerLayout.Axis = LayoutAxis.Horizontal;
		}

		[TearDown]
		public void TearDown()
		{
			m_children.Clear();
			Object.DestroyImmediate(m_outer.gameObject);
		}

		[TestCase(1, 0, false)]
		[TestCase(2, 1, false)]
		[TestCase(8, 3, false)]
		[TestCase(0, 1, false)]
		[TestCase(1, 0, true)]
		[TestCase(2, 1, true)]
		[TestCase(8, 3, true)]
		[TestCase(3, 8, true)]
		public void MeasuresCurrentChildrenWhenNotArranged(int before, int after, bool wrap)
		{
			m_innerLayout.Wrap = wrap;

			AddChildren(Mathf.Max(before, after));

			SetActiveCount(before);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_inner);

			SetActiveCount(after);
			Assert.DoesNotThrow(() => LayoutRebuilder.ForceRebuildLayoutImmediate(m_outer));

			var lines = wrap ? Mathf.CeilToInt(after / (float) PER_LINE) : Mathf.Min(after, 1);

			Assert.AreEqual(lines, m_innerLayout.LineCount);
			Assert.AreEqual(lines * CHILD_HEIGHT, LayoutUtility.GetPreferredHeight(m_inner), TOLERANCE);
		}

		private void AddChildren(int count)
		{
			for (var i = 0; i < count; i++) {
				var child = CreateRect("Child " + i, m_inner);

				var item = child.gameObject.AddComponent<LayoutItem>();
				item.PreferredWidth = CHILD_WIDTH;
				item.PreferredHeight = CHILD_HEIGHT;

				m_children.Add(child.gameObject);
			}
		}

		private void SetActiveCount(int count)
		{
			for (var i = 0; i < m_children.Count; i++) {
				m_children[i].SetActive(i < count);
			}
		}

		private static RectTransform CreateRect(string name, Transform parent)
		{
			var gameObject = new GameObject(name, typeof(RectTransform));
			gameObject.transform.SetParent(parent, false);

			return (RectTransform) gameObject.transform;
		}
	}
}
