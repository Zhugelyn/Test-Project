using System;
using System.Collections;
using UnityEngine;

namespace Gun.FireStrategy
{
    public class AutoFireStrategy :IFireStrategy, IDisposable
    {
        private readonly MonoBehaviour _runner;
        private readonly float _fireRate;
        private Coroutine _routine;

        public AutoFireStrategy(MonoBehaviour runner, float fireRate)
        {
            _runner = runner;
            _fireRate = fireRate;
        }

        public void OnShootPerformed(IGun gun)
        {
            _routine = _runner.StartCoroutine(FireRoutine(gun));
        }

        public void OnShootCanceled(IGun gun)
        {
            Dispose();
        }

        private IEnumerator FireRoutine(IGun gun)
        {
            var wait = new WaitForSeconds(1f / _fireRate);
            while (true) { gun.Shoot(); yield return wait; }
        }

        public void Dispose()
        {
            if (_routine != null) 
            { 
                _runner.StopCoroutine(_routine); 
                _routine = null; 
            }
        }
    }
}