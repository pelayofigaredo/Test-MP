using UnityEngine;
using Normal.Realtime;
using System;
namespace Ejemplo
{
    [RealtimeModel]
    public partial class EjemploModel
    {
        [RealtimeProperty(1, true, true)]
        int _myInt;
    }

    public class NewMonoBehaviourScript : RealtimeComponent<EjemploModel>
    {

        protected override void OnRealtimeModelReplaced(EjemploModel previousModel, EjemploModel currentModel)
        {
            if (previousModel != null)
            {
                previousModel.myIntDidChange -= MyIntDidChange;
            }
            if (currentModel != null)
            {
                if (currentModel.isFreshModel)
                {
                    currentModel.myInt = 0;
                }
                else
                {
                    MyIntDidChange(currentModel, currentModel.myInt);
                }

                currentModel.myIntDidChange += MyIntDidChange;
            }
        }

        private void MyIntDidChange(EjemploModel model, int value)
        {
            Debug.Log("MyInt changed to: " + value);
        }



        void Update()
        {
            if(model != null)
            {
               if (Input.GetKeyDown(KeyCode.Alpha1))
               {
                   model.myInt = 1;
                }
                if (Input.GetKeyDown(KeyCode.Alpha2))
                {
                    model.myInt = 2;
                }
                if (Input.GetKeyDown(KeyCode.Alpha3))
                {
                    model.myInt = 3;
                }
                if (Input.GetKeyDown(KeyCode.Alpha4))
                {
                    model.myInt = 4;
                }
            }
        }
    }
}