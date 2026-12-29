
using UnityEngine;

public class ParallaxLoop : MonoBehaviour
{
    [SerializeField] private Transform spriteA;
    [SerializeField] private Transform spriteB;
    [SerializeField] private float velocidade = 1f;
    [SerializeField] private Camera cameraPrincipal;

    private SpriteRenderer srA;
    private SpriteRenderer srB;

    private float largura;
    private float limiteEsquerdo;

    private void Start()
    {
        srA = spriteA.GetComponent<SpriteRenderer>();
        srB = spriteB.GetComponent<SpriteRenderer>();

        largura = srA.bounds.size.x;

        if (cameraPrincipal == null)
            cameraPrincipal = Camera.main;
    }

    private void Update()
    {
        float movimento = velocidade * Time.deltaTime;

        spriteA.position += Vector3.left * movimento;
        spriteB.position += Vector3.left * movimento;

        limiteEsquerdo = cameraPrincipal.transform.position.x
            - cameraPrincipal.orthographicSize
            * cameraPrincipal.aspect;

        VerificarLoop(spriteA, srA, spriteB, srB);
        VerificarLoop(spriteB, srB, spriteA, srA);
    }

    private void VerificarLoop(
        Transform sprite,
        SpriteRenderer sr,
        Transform outro,
        SpriteRenderer srOutro)
    {
        if (sr.bounds.max.x <= limiteEsquerdo)
        {
            sprite.position = new Vector3(
                srOutro.bounds.max.x + largura / 2f,
                sprite.position.y,
                sprite.position.z
            );
        }
    }
}
