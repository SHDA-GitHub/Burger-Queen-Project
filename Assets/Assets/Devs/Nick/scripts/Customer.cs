using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Customer : MonoBehaviour
{
   NavMeshAgent agent;
    [SerializeField] Transform AgentDestination;
    private bool CustomerHasSpot;
    public bool GaveReceipt;
    [SerializeField]List<string> Foods;
    [SerializeField] List<string> Drinks;
    public string Chosenfood;
    public string ChosenDrink;
    CustomerSpot CustomerSpot;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        CustomerHasSpot = false;
        ChooseItems();
        GaveReceipt = false;
        
    }

    
    void Update()
    {
        if( Vector3.Distance(AgentDestination.position, agent.transform.position) <= 0.1f)
        {
            agent.destination = agent.transform.position;
        }
        else if(Vector3.Distance(AgentDestination.position, agent.transform.position) >= 0.2f)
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
        
    public void DestroyCustomer()
    {
        CustomerSpot.IsFree = true;
        
        Destroy(gameObject);

        
    }
                
            
}

