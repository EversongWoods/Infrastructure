#if DOTWEEN_ENABLED
using System;
using UnityEditor.IMGUI.Controls;

namespace Origine.Sequencer
{
    public sealed class AnimationStepAdvancedDropdownItem : AdvancedDropdownItem
    {
        private readonly Type animationStepType;
        public Type AnimationStepType => animationStepType;

        public AnimationStepAdvancedDropdownItem(AnimationStep animationStep, string displayName) : base(displayName)
        {
            animationStepType = animationStep.GetType();
        }
    }
}
#endif