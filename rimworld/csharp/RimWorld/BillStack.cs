using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class BillStack : Saveable
{
	public const int MaxCount = 10;

	private List<Bill> bills = new List<Bill>();

	public Bill this[int index] => bills[index];

	public int Count => bills.Count;

	public IEnumerator<Bill> GetEnumerator()
	{
		return bills.GetEnumerator();
	}

	public void AddBill(RecipeDef recipe)
	{
		bills.Add(new Bill(recipe));
	}

	public void Delete(Bill bill)
	{
		bill.deleted = true;
		bills.Remove(bill);
	}

	public void Reorder(Bill bill, int offset)
	{
		int num = bills.IndexOf(bill);
		num += offset;
		if (num >= 0)
		{
			bills.Remove(bill);
			bills.Insert(num, bill);
		}
	}

	public int IndexOf(Bill bill)
	{
		return bills.IndexOf(bill);
	}

	public void Notify_BillDone(Bill bill)
	{
		if (bill.repeatMode == BillRepeatMode.RepeatCount)
		{
			bill.repeatCount--;
			if (bill.repeatCount == 0)
			{
				Messages.Message("MessageBillComplete".Translate(bill.Label), MessageSound.Benefit);
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref bills, "bills", LookMode.Deep);
	}
}
