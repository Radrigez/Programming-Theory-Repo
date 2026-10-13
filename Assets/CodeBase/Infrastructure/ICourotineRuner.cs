using System.Collections;
using UnityEngine;

namespace CodeBase.Infrastructure
{
    public interface ICourotineRuner
    {
        Coroutine StartCoroutine(IEnumerator enumerator);
    }
}