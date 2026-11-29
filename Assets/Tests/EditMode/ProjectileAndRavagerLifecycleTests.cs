#if UNITY_EDITOR && UNITY_INCLUDE_TESTS
using System.Reflection;
using IdleDefenseSurvival.Enemy;
using IdleDefenseSurvival.Manager;
using NUnit.Framework;
using UnityEngine;
using ProjectileComponent = IdleDefenseSurvival.Player.Projectile;

namespace IdleDefenseSurvival.Tests
{
    public sealed class ProjectileAndRavagerLifecycleTests
    {
        private static readonly BindingFlags InstancePrivate =
            BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly FieldInfo ProjectilePoolInstanceField = typeof(ProjectilePool).GetField(
            "_instance",
            BindingFlags.Static | BindingFlags.NonPublic);
        private static readonly MethodInfo ProjectileFixedUpdate = typeof(ProjectileComponent).GetMethod(
            "FixedUpdate",
            InstancePrivate);
        private static readonly MethodInfo ProjectileUpdate = typeof(ProjectileComponent).GetMethod(
            "Update",
            InstancePrivate);
        private static readonly MethodInfo EnemyFixedUpdate = typeof(EnemyAi).GetMethod(
            "FixedUpdate",
            InstancePrivate);

        private ProjectilePool _previousPool;
        private GameObject _poolObject;
        private GameObject _projectilePrefab;
        private GameObject _targetObject;
        private ProjectilePool _pool;
        private ProjectileComponent _projectile;

        private GameObject _playerObject;
        private GameObject _ravagerObject;
        private Rigidbody2D _ravagerBody;
        private EnemyAi _ravager;

        [TearDown]
        public void TearDown()
        {
            if (_poolObject != null)
                Object.DestroyImmediate(_poolObject);
            if (_projectilePrefab != null)
                Object.DestroyImmediate(_projectilePrefab);
            if (_targetObject != null)
                Object.DestroyImmediate(_targetObject);
            if (_ravagerObject != null)
                Object.DestroyImmediate(_ravagerObject);
            if (_playerObject != null)
                Object.DestroyImmediate(_playerObject);

            ProjectilePoolInstanceField.SetValue(null, _previousPool);
        }

        [SetUp]
        public void SetUp()
        {
            _previousPool = (ProjectilePool)ProjectilePoolInstanceField.GetValue(null);
            ProjectilePoolInstanceField.SetValue(null, null);
            CreateProjectilePool();
        }

        [Test]
        public void Projectile_ReturnsToPoolWhenTargetIsDisabled()
        {
            _targetObject = new GameObject("DisabledTarget");
            SetField(_projectile, "_target", _targetObject.transform);
            _targetObject.SetActive(false);

            ProjectileFixedUpdate.Invoke(_projectile, null);

            Assert.IsFalse(_projectile.gameObject.activeSelf);
            Assert.AreEqual(0, _pool.GetStats().active);
        }

        [Test]
        public void Projectile_ReturnsToPoolWhenTargetDies()
        {
            _targetObject = new GameObject("DeadTarget");
            SetField(_projectile, "_target", _targetObject.transform);
            SetField(_projectile, "_isEnemyDied", true);

            ProjectileUpdate.Invoke(_projectile, null);

            Assert.IsFalse(_projectile.gameObject.activeSelf);
            Assert.AreEqual(0, _pool.GetStats().active);
        }

        [Test]
        public void Projectile_ReturnsToPoolAfterMaximumLifetime()
        {
            _targetObject = new GameObject("ActiveTarget");
            SetField(_projectile, "_target", _targetObject.transform);
            SetField(_projectile, "_maxLifetime", 0f);

            ProjectileUpdate.Invoke(_projectile, null);

            Assert.IsFalse(_projectile.gameObject.activeSelf);
            Assert.AreEqual(0, _pool.GetStats().active);
        }

        [Test]
        public void Projectile_ReturnsToPoolWhenItReachesTargetWithoutTriggerCallback()
        {
            _targetObject = new GameObject("NearbyEnemy");
            _targetObject.AddComponent<Rigidbody2D>();
            _targetObject.AddComponent<EnemyAi>();
            _targetObject.transform.position = _projectile.transform.position + Vector3.right * 0.1f;
            SetField(_projectile, "_target", _targetObject.transform);

            ProjectileFixedUpdate.Invoke(_projectile, null);

            Assert.IsFalse(_projectile.gameObject.activeSelf);
            Assert.AreEqual(0, _pool.GetStats().active);
        }

        [Test]
        public void EnemyProjectileReturnsToPoolWhenTargetHasNoPlayerComponent()
        {
            _targetObject = new GameObject("InvalidPlayerTarget");
            SetField(_projectile, "_owner", ProjectileOwner.Enemy);
            SetField(_projectile, "_target", _targetObject.transform);
            string loggedError = null;
            Application.LogCallback captureError = (message, _, type) =>
            {
                if (type == LogType.Error)
                    loggedError = message;
            };
            Application.logMessageReceived += captureError;

            try
            {
                ProjectileFixedUpdate.Invoke(_projectile, null);
            }
            finally
            {
                Application.logMessageReceived -= captureError;
            }

            Assert.AreEqual(
                "[Projectile] Enemy projectile target 'InvalidPlayerTarget' has no Player component; returning it to the pool.",
                loggedError);
            Assert.IsFalse(_projectile.gameObject.activeSelf);
            Assert.AreEqual(0, _pool.GetStats().active);
        }

        [Test]
        public void RavagerStopsOutsideAttackRangeAndChargesTowardWindupPosition()
        {
            CreateRavager();
            _playerObject.transform.position = new Vector3(4f, 0f, 0f);
            EnemyFixedUpdate.Invoke(_ravager, null);
            Assert.IsTrue(GetField<bool>(_ravager, "_isChargingUp"));
            Assert.AreEqual(Vector2.zero, _ravagerBody.linearVelocity);

            _playerObject.transform.position = new Vector3(0f, 2f, 0f);
            SetField(_ravager, "_chargeWindupEndTime", Time.time - 1f);
            EnemyFixedUpdate.Invoke(_ravager, null);

            Assert.IsTrue(GetField<bool>(_ravager, "_isCharging"));
            Assert.AreEqual(new Vector2(4f, 0f), GetField<Vector2>(_ravager, "_chargeTargetPosition"));
            Assert.That(_ravagerBody.linearVelocity.x, Is.EqualTo(8f).Within(0.01f));
            Assert.That(_ravagerBody.linearVelocity.y, Is.EqualTo(0f).Within(0.01f));
            Assert.That(GetField<float>(_ravager, "_chargeEndTime") - Time.time, Is.EqualTo(2f).Within(0.02f));

            _ravagerBody.position = new Vector2(3.95f, 0f);
            EnemyFixedUpdate.Invoke(_ravager, null);
            Assert.That(
                _ravagerBody.linearVelocity.x,
                Is.EqualTo(0.05f / Time.fixedDeltaTime).Within(0.01f));
            Assert.AreEqual(0f, _ravagerBody.linearVelocity.y);

            _ravagerBody.position = new Vector2(4f, 0f);
            EnemyFixedUpdate.Invoke(_ravager, null);

            Assert.IsFalse(GetField<bool>(_ravager, "_isCharging"));
            Assert.AreEqual(Vector2.zero, _ravagerBody.linearVelocity);
        }

        [Test]
        public void RavagerKnockbackCancelsWindupWithoutMovingIt()
        {
            CreateRavager();
            _playerObject.transform.position = new Vector3(4f, 0f, 0f);
            EnemyFixedUpdate.Invoke(_ravager, null);
            Assert.IsTrue(GetField<bool>(_ravager, "_isChargingUp"));

            _ravager.ApplyKnockback(Vector2.left, 5f);
            EnemyFixedUpdate.Invoke(_ravager, null);

            Assert.IsFalse(GetField<bool>(_ravager, "_isChargingUp"));
            Assert.AreEqual(Vector2.zero, _ravagerBody.linearVelocity);
        }

        private void CreateProjectilePool()
        {
            _projectilePrefab = new GameObject("ProjectilePrefab");
            _projectilePrefab.AddComponent<Rigidbody2D>();
            _projectilePrefab.AddComponent<CircleCollider2D>();
            _projectilePrefab.AddComponent<ProjectileComponent>();
            _projectilePrefab.SetActive(false);

            _poolObject = new GameObject("ProjectilePool");
            _poolObject.SetActive(false);
            _pool = _poolObject.AddComponent<ProjectilePool>();
            SetField(_pool, "_projectilePrefab", _projectilePrefab);
            SetField(_pool, "_initialPoolSize", 1);
            _poolObject.SetActive(true);

            _projectile = _pool.Get();
        }

        private void CreateRavager()
        {
            _playerObject = new GameObject("Player");
            _playerObject.tag = "Player";
            _playerObject.transform.position = new Vector3(4f, 0f, 0f);

            _ravagerObject = new GameObject("Ravager");
            _ravagerBody = _ravagerObject.AddComponent<Rigidbody2D>();
            _ravagerBody.gravityScale = 0f;
            _ravager = _ravagerObject.AddComponent<EnemyAi>();

            SetField(_ravager, "_player", _playerObject.transform);
            SetField(_ravager, "_hasChargeBehavior", true);
            SetField(_ravager, "_attackRange", 2.5f);
            SetField(_ravager, "_moveSpeed", 1f);
            SetField(_ravager, "_chargeWindupDuration", 1f);
            SetField(_ravager, "_chargeDuration", 2f);
            SetField(_ravager, "_chargeSpeedMultiplier", 8f);
            SetField(_ravager, "_lastFixedUpdateTime", Time.time - 1f);
            GameObject dizzyEffect = new GameObject("DizzyEffect");
            dizzyEffect.transform.SetParent(_ravagerObject.transform);
            SetField(_ravager, "_dizzyEffect", dizzyEffect);
        }

        private static void SetField<T>(object target, string fieldName, T value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, InstancePrivate);
            Assert.IsNotNull(field, $"Expected private field '{fieldName}' to exist.");
            field.SetValue(target, value);
        }

        private static T GetField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, InstancePrivate);
            Assert.IsNotNull(field, $"Expected private field '{fieldName}' to exist.");
            return (T)field.GetValue(target);
        }
    }
}
#endif
