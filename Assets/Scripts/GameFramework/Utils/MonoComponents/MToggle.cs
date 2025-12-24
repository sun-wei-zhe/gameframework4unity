// 文件功能：扩展 Unity Toggle，提供勾选时批量显隐物体与点击音效能力。
// 模块归属：GameFramework.Utils.MonoComponents。
// 关键依赖：UnityEngine.UI.Toggle。

using GameFramework.GameCore;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

	[HideMonoScript]
	public class MToggle : Toggle
	{
		private const int DefaultClickAudioId = 2026;

		[BoxGroup("扩展设置"), LabelText("Toggle 激活时显示的物体")]
		public GameObject[] m_onGameObjects;

		[BoxGroup("扩展设置"), LabelText("Toggle 隐藏时显示的物体")]
		public GameObject[] m_NotOnGameObjects;

		[BoxGroup("扩展设置"), LabelText("点击音效 Clip Id"), Tooltip("音效配置：-1 表示无音效，0 表示默认音效，其余为具体 Audio 表 ID。")]
		public int clipId = 0;

		protected override void Awake()
		{
			base.Awake();
			ApplyState(isOn);
			onValueChanged.AddListener(HandleValueChanged);
		}

		protected override void OnDestroy()
		{
			onValueChanged.RemoveListener(HandleValueChanged);
			base.OnDestroy();
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			PlayClickAudio();
		}

		private void HandleValueChanged(bool isOnValue)
		{
			ApplyState(isOnValue);
		}

		private void ApplyState(bool isOnValue)
		{
			UpdateGroup(m_onGameObjects, isOnValue);
			UpdateGroup(m_NotOnGameObjects, !isOnValue);
		}

		private static void UpdateGroup(GameObject[] targets, bool active)
		{
			if (targets == null)
			{
				return;
			}

			for (int i = 0; i < targets.Length; i++)
			{
				GameObject target = targets[i];
				if (target == null)
				{
					continue;
				}

				if (target.activeSelf != active)
				{
					target.SetActive(active);
				}
			}
		}

		private void PlayClickAudio()
		{
			if (clipId < 0 || Game.Audio == null)
			{
				return;
			}

			int audioId = clipId == 0 ? DefaultClickAudioId : clipId;
			Game.Audio.PlayAudio(audioId);
		}

#if UNITY_EDITOR
		protected override void OnValidate()
		{
			base.OnValidate();
			ApplyState(isOn);
		}
#endif
	}