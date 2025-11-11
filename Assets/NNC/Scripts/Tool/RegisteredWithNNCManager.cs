using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class RegisteredWithNNCManager : PropertyAttribute
{
    //This attribute needs to be in scripts that implement one of the following interfaces

    //NNC_IFriendlyEntity
    //NNC_INeutralEntity
    //NNC_IHostileEntity
    //NNC_IInteractableOnject

    //You should only place this attribute after the object adds and removes itself from its respective list from the Manager

}
