using UnityEngine;

namespace Commander
{
    public class LookAt : MonoBehaviour
    {
        [SerializeField] Transform tr;
        [SerializeField] Transform trAlvo;
        [SerializeField] float velRotacao = 3f;
        void Start()
        {
            tr = transform;

            Vector3 direcao = trAlvo.position - tr.position;
            
            direcao.y = 0;

            if (direcao.sqrMagnitude > 0.001f)
            {
                tr.rotation = Quaternion.LookRotation(direcao);
            }
        }

        // Update is called once per frame
        void Update()
        {
            Vector3 direcao = trAlvo.position - tr.position;

            direcao.y = 0;

            if (direcao.sqrMagnitude < 0.001f)
            {
               return; 
            }
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);

            tr.rotation = Quaternion.Slerp(tr.rotation, rotacaoAlvo, Time.deltaTime * velRotacao);
        }

        void SeguirBarco()
        {
            
        }
    }
}
