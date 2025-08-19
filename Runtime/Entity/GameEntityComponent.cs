using System;
using System.Collections;
using System.Runtime.CompilerServices;

using R3;

using UnityEngine;

namespace Origine
{
    public abstract class GameEntityComponent<TEntity> : EntityComponent where TEntity : GameEntity
    {
        public TEntity Owner { get; private set; }
        public Transform Transform => Owner.Self.transform;

        protected CompositeDisposable disposables;

        public override void OnCreate(Entity gameEntity)
        {
            base.OnCreate(gameEntity);
            disposables = new CompositeDisposable();
            Owner = gameEntity as TEntity;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            disposables.Dispose();
        }
    }
}