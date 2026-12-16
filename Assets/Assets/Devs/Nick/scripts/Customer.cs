using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Customer : MonoBehaviour
{
    [Header("components")]
    Player Player;
    NavMeshAgent agent;
    CustomerSpot CustomerSpot;
    [Header("stats and navmesh")]
    [SerializeField] Transform AgentDestination;
    [SerializeField] float RotationSpeed;
    public bool CustomerHasSpot;
    public bool GaveReceipt;
    [Header("receipt stuff")]
    [SerializeField] public List<string> Foods;
    [SerializeField] public List<string> Drinks;
    public string Chosenfood;
    public string ChosenDrink;
    public ReceiptData CustomerReceipt;
    [Header("Customer reset")]
    [SerializeField] private Transform SpawnPoint;

    void Start()
    {
        Player = FindAnyObjectByType<Player>();
        agent = GetComponent<NavMeshAgent>();
        CustomerHasSpot = false;
        ChooseItems();
        GaveReceipt = false;
    }

    
    void Update()
    {        
        if (Chosenfood == "Delivered!" && ChosenDrink == "Delivered!")
        {
            Debug.Log("Customer served");
            ResetOrder();
        }   

        if(AgentDestination == null) { return; }

        if( Vector3.Distance(AgentDestination.position, agent.transform.position) <= 0.4f)
        {
            AgentDestination = null;
            
        }
        else if(Vector3.Distance(AgentDestination.position, agent.transform.position) >= 0.4f)
        { 
            agent.SetDestination(AgentDestination.position);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("CustomerSpot") && CustomerHasSpot == false)
        {
            CustomerSpot = other.gameObject.GetComponent<CustomerSpot>();
            if(CustomerSpot == null)return;
            else if(CustomerSpot.IsFree == true)
            {
                agent.SetDestination(other.gameObject.transform.position);
                AgentDestination = other.gameObject.transform;
                CustomerSpot.IsFree = false;
                CustomerHasSpot = true;
            }
            else return;
        }
    }
    private void ChooseItems()
    {
        int FoodChoise = Random.Range(0,Foods.Count);
        int DrinkChoise = Random.Range(0, Drinks.Count);
        Chosenfood = Foods[FoodChoise];
        ChosenDrink = Drinks[DrinkChoise];
        
    }

    public bool RemoveFood(string foodName)
    {
        if (Chosenfood == foodName)
        {
            Chosenfood = null;
            CustomerReceipt.UpdateFood("Delivered!");

            return true;
        }

        return false;
    }

    public bool RemoveDrink(string drinkName)
    {
        if (ChosenDrink == drinkName)
        {
            ChosenDrink = null;
            CustomerReceipt.UpdateDrink("Delivered!");

            return true;
        }

        return false;
    }

    public void DestroyCustomer()
    {
        Destroy(gameObject);
    }

    public void ResetOrder()
    {
        if (CustomerReceipt != null)
        {
            Destroy(CustomerReceipt.gameObject);
            CustomerReceipt = null;
        }

        if (CustomerSpot != null)
        {
            CustomerSpot.IsFree = true;
            CustomerSpot = null;
        }

        CustomerHasSpot = false;

        Chosenfood = null;
        ChosenDrink = null;

        ChooseItems();

        GaveReceipt = false;

        if (SpawnPoint != null)
        {
            agent.ResetPath();
            agent.Warp(SpawnPoint.position);

            transform.rotation = SpawnPoint.rotation;
            agent.SetDestination(AgentDestination.position);

            AgentDestination = null;
        }
    }
}

