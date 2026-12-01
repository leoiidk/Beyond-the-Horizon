using Player;
using UnityEngine;

namespace Itens
{
    public class SpawnDeItens : MonoBehaviour
    {
        [Header("Item")]
        [Tooltip("Objeto 3D do item que vai aparecer no mapa (precisa do ItemDeMunicao)")]
        [SerializeField] GameObject prefabItem;
        [Tooltip("Tempo em segundos que o item fica visível e consumível")]
        [SerializeField, Min(0)] float tempoVisivel = 3f;

        [Header("Referências")]
        [Tooltip("Balas e posição do player: o item aparece quando as balas acabam")]
        [SerializeField] PlayerData playerData;
        [Tooltip("Centro da zona negativa (usa a posição atual do boss)")]
        [SerializeField] Transform trBoss;
        [Tooltip("Limite do cenário (hoje é o \"invisible wall\")")]
        [SerializeField] Collider limiteDoCenario;

        [Header("Zonas")]
        [Tooltip("Diâmetro da zona em volta do boss onde o item NÃO pode aparecer")]
        [SerializeField] float diametroZonaNegativa = 20f;
        [Tooltip("Distância mínima do player em que o item pode aparecer")]
        [SerializeField, Min(0)] float raioLongeDoPlayer = 15f;
        [Tooltip("Distância máxima do player em que o item pode aparecer")]
        [SerializeField, Min(0)] float raioPertoDoPlayer = 25f;
        [Tooltip("Altura (Y) em que o item aparece, ex.: nível da água")]
        [SerializeField] float alturaDoSpawn;
        [SerializeField] int maxTentativas = 30;

        GameObject itemAtual;

        void Awake()
        {
            if (playerData == null)
            {
                Debug.LogError("[SpawnDeItens] playerData não configurado no Inspector", this);
            }
        }

        void Update()
        {
            // um item por vez; se ele sumir sem ser pego e o player seguir sem balas, nasce outro
            if (playerData != null && !playerData.HasBullets && itemAtual == null)
            {
                itemAtual = SpawnarItem();
            }
        }

        [ContextMenu("Spawnar Item")]
        public GameObject SpawnarItem()
        {
            if (prefabItem == null || trBoss == null || playerData == null)
            {
                Debug.LogWarning("[SpawnDeItens] prefabItem, trBoss ou playerData não configurado", this);
                return null;
            }

            for (int i = 0; i < maxTentativas; i++)
            {
                Vector3 ponto = SortearPontoPertoDoPlayer();
                if (EstaDentroDoLimite(ponto) && EstaForaDaZonaNegativa(ponto))
                {
                    GameObject item = Instantiate(prefabItem, ponto, Quaternion.identity);
                    Destroy(item, tempoVisivel);
                    return item;
                }
            }

            Debug.LogWarning($"[SpawnDeItens] Nenhum ponto válido em {maxTentativas} tentativas. Confira os raios do player, a zona negativa e o limite do cenário.", this);
            return null;
        }

        // sorteio uniforme no anel em volta do player, entre a distância mínima e a máxima
        Vector3 SortearPontoPertoDoPlayer()
        {
            float raio = Mathf.Sqrt(Random.Range(raioLongeDoPlayer * raioLongeDoPlayer, raioPertoDoPlayer * raioPertoDoPlayer));
            float angulo = Random.Range(0f, Mathf.PI * 2f);

            Vector3 centro = PosicaoDoPlayerNoPlano();
            return new Vector3(centro.x + Mathf.Cos(angulo) * raio, alturaDoSpawn, centro.z + Mathf.Sin(angulo) * raio);
        }

        bool EstaDentroDoLimite(Vector3 ponto)
        {
            if (limiteDoCenario == null) return true;

            Bounds limites = limiteDoCenario.bounds;
            if (ponto.x < limites.min.x || ponto.x > limites.max.x || ponto.z < limites.min.z || ponto.z > limites.max.z)
            {
                return false;
            }

            // se o caminho do boss até o ponto atravessa a parede, o ponto está fora do cenário
            // testa nos dois sentidos porque o raycast só acerta a face da frente do MeshCollider
            Vector3 centro = CentroDoBoss();
            return !AtravessaLimite(centro, ponto) && !AtravessaLimite(ponto, centro);
        }

        bool AtravessaLimite(Vector3 origem, Vector3 destino)
        {
            Vector3 direcao = destino - origem;
            RaycastHit[] hits = Physics.RaycastAll(origem, direcao.normalized, direcao.magnitude, ~0, QueryTriggerInteraction.Collide);
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == limiteDoCenario) return true;
            }
            return false;
        }

        // distância só no plano XZ, a altura do boss não conta
        bool EstaForaDaZonaNegativa(Vector3 ponto)
        {
            Vector3 centro = CentroDoBoss();
            Vector2 diferenca = new Vector2(ponto.x - centro.x, ponto.z - centro.z);
            float raioNegativo = diametroZonaNegativa * 0.5f;
            return diferenca.sqrMagnitude >= raioNegativo * raioNegativo;
        }

        Vector3 CentroDoBoss()
        {
            return new Vector3(trBoss.position.x, alturaDoSpawn, trBoss.position.z);
        }

        Vector3 PosicaoDoPlayerNoPlano()
        {
            Vector3 posPlayer = playerData.transform.position;
            return new Vector3(posPlayer.x, alturaDoSpawn, posPlayer.z);
        }

        void OnValidate()
        {
            if (raioPertoDoPlayer < raioLongeDoPlayer)
            {
                raioPertoDoPlayer = raioLongeDoPlayer;
            }
        }

        void OnDrawGizmos()
        {
            if (trBoss != null)
            {
                // círculos achatados no plano XZ
                Gizmos.matrix = Matrix4x4.TRS(CentroDoBoss(), Quaternion.identity, new Vector3(1f, 0.001f, 1f));
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(Vector3.zero, diametroZonaNegativa * 0.5f);
                Gizmos.matrix = Matrix4x4.identity;
            }

            if (playerData != null)
            {
                Gizmos.matrix = Matrix4x4.TRS(PosicaoDoPlayerNoPlano(), Quaternion.identity, new Vector3(1f, 0.001f, 1f));
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(Vector3.zero, raioLongeDoPlayer);
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(Vector3.zero, raioPertoDoPlayer);
                Gizmos.matrix = Matrix4x4.identity;
            }

            if (limiteDoCenario != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(limiteDoCenario.bounds.center, limiteDoCenario.bounds.size);
            }
        }
    }
}
