using System;
using System.Collections;

[Serializable] // NEEDS to be serializable in order for lists of this type to not be reset on reload
public abstract class SequenceStep
{
    public abstract IEnumerator Run(SequenceController controller);
}