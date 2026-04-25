using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms;


public class Controle : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField]private float ForcaDaGravidade;
    
    private float inputDeMovimento;
    private float inputDeRotacao;

    [SerializeField] private float velocidadeFrontalNormal;
    [SerializeField]private float velocidadeFrontalComFreio;
    private float velocidadeFrontalAtual;

    [Space(10)]

    [SerializeField]private float velocidadeTraseiraNormal;
    [SerializeField]private float velocidadeTraseiraComFreio;
    private float velocidadeTraseiraAtual;

    [Space(10)]

    [SerializeField]private float velocidadeDeRotacaoDoCarro;

    [SerializeField]private float dragNormal;
    [SerializeField]private float dragComFreio;

    [SerializeField]private float anguloMaxDeRotacaoDasRodas;
    [Space(10)]
    [SerializeField]private Transform rodaFrontalEsquerda;
    [SerializeField]private Transform rodaFrontalDireita;

    [SerializeField]private float velocidadeDeInclinacaoNaRampa;
    [SerializeField]private float tamanhoDosRaiosDeVerificacao;
    [SerializeField]private Transform localDoRaioDeVerificacao01;
    [SerializeField]private Transform localDoRaioDeVerificacao02;
    [SerializeField]private LayerMask layerDoChao;
    private RaycastHit localAtingidoPeloRaio;
    private bool estaNoChao;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    private void Start()
    {
        velocidadeFrontalAtual = velocidadeFrontalNormal;
        velocidadeTraseiraAtual = velocidadeTraseiraNormal;

        rb.linearDamping = dragNormal;
    }

    
    private void Update()
    {
        ReceberTeclas();
        RotacionarRodas();
        InclinarNaRampa();
        
    }

    private void FixedUpdate()
    {
        AplicarGravidade();
        MoverCarro();
        RotacionarCarro();
    }

    private void AplicarGravidade()
    {
        if (!estaNoChao)
        {
            rb.AddForce(-Vector3.up*ForcaDaGravidade);
        }
    }

    private void ReceberTeclas()
    {
        inputDeMovimento =  Input.GetAxisRaw("Vertical");
        inputDeRotacao = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.Space))
        {
            FrearCarro();
        }
        else
        {
            ParardeFrear();
        }
        
    }

    private void RotacionarRodas()
    {
        rodaFrontalEsquerda.localRotation = Quaternion.Euler(rodaFrontalEsquerda.localRotation.eulerAngles.x,(inputDeRotacao *anguloMaxDeRotacaoDasRodas), rodaFrontalEsquerda.localRotation.eulerAngles.z);

        rodaFrontalDireita.localRotation = Quaternion.Euler(rodaFrontalDireita.localRotation.eulerAngles.x,(inputDeRotacao *anguloMaxDeRotacaoDasRodas), rodaFrontalDireita.localRotation.eulerAngles.z);
    }

    private void InclinarNaRampa()
    {
        Vector3 normalDoPiso = Vector3.zero;

        if(Physics.Raycast(localDoRaioDeVerificacao01.position,-transform.up,out localAtingidoPeloRaio,tamanhoDosRaiosDeVerificacao, layerDoChao))
        {
            estaNoChao = true;
            normalDoPiso = localAtingidoPeloRaio.normal;
        }
        else
        {
            estaNoChao = false;
            normalDoPiso = Vector3.zero;
        }

         if(Physics.Raycast(localDoRaioDeVerificacao02.position,-transform.up,out localAtingidoPeloRaio,tamanhoDosRaiosDeVerificacao, layerDoChao))
        {
            estaNoChao = true;
            normalDoPiso = (normalDoPiso + localAtingidoPeloRaio.normal)/2f;
        }

       if (estaNoChao)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation,Quaternion.FromToRotation(transform.up,normalDoPiso)*transform.rotation,velocidadeDeInclinacaoNaRampa* Time.deltaTime);
        }
        /*else
        {
            transform.rotation = Quaternion.Lerp(transform.rotation,Quaternion.FromToRotation(transform.up,normalDoPiso),velocidadeDeInclinacaoNaRampa* Time.deltaTime);
        }*/
    }

    private void MoverCarro()
    {
        if(inputDeMovimento > 0f)
        {
            rb.AddForce(transform.forward * velocidadeFrontalAtual * inputDeMovimento, ForceMode.Acceleration);
        }

        else if(inputDeMovimento < 0f)
        {
            rb.AddForce(transform.forward * velocidadeTraseiraAtual * inputDeMovimento, ForceMode.Acceleration);
        }
    }

    private void FrearCarro()
    {
        velocidadeFrontalAtual = velocidadeFrontalComFreio;
        velocidadeTraseiraAtual = velocidadeTraseiraComFreio;

        rb.linearDamping = dragComFreio;
    }

    private void ParardeFrear()
    {
        velocidadeFrontalAtual = velocidadeFrontalNormal;
        velocidadeTraseiraAtual = velocidadeTraseiraNormal;

        rb.linearDamping = dragNormal;
    }

    private void RotacionarCarro()  
    {
        float novaRotacao = inputDeRotacao * velocidadeDeRotacaoDoCarro * inputDeMovimento * Time.deltaTime;
        transform.Rotate(0f,novaRotacao,0f,Space.World);
    }
}
