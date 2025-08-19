using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Origine
{
    /// <summary>
    /// 更新组件
    /// </summary>
    public interface IUpdatable
    {
        bool Enabled => true;
        void OnUpdate(float deltaTime);
    }
}
