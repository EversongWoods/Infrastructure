/*
<copyright file="BGDiagramEdge.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGDiagramEdge: Edge
    {
        private RoleEnum role;

        public RoleEnum Role
        {
            get => role;
            set
            {
                //not working
                /*
                role = value;
                switch (role)
                {
                    case RoleEnum.Regular:
                        break;
                    case RoleEnum.Nested:
                        edgeControl.inputColor = Color.yellow;
                        edgeControl.outputColor = Color.yellow;
                        edgeControl.fromCapColor = Color.yellow;
                        edgeControl.toCapColor = Color.yellow;
                        MarkDirtyRepaint();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            */
            }
        }

        public enum RoleEnum : byte
        {
            Regular,
            Nested,
        }
        
        
    }
}