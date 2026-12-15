using CodeBase.CameraLogic;
using CodeBase.Data;
using CodeBase.Infrastructure;
using CodeBase.Infrastructure.Services;
using CodeBase.Infrastructure.Services.PersistenProgress;
using CodeBase.Service.Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace CodeBase.Hero
{
    public class HeroMove : MonoBehaviour, ISavedProgress
    {
       // public CharacterController characterController;
        public float movementSpeed;
        private IInputService _inputService;
        private Camera _camera;
        public SpriteRenderer spriteRenderer;
        public Rigidbody2D rig;
        [SerializeField] private HeroAnimation heroAnimation;
        private Vector2 movementVector;

        private void Awake()
        {
            _inputService = AllServices.Container.Single<IInputService>();
            rig = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _camera = Camera.main;
        }

        void Update()
        {
            movementVector = Vector2.zero;
            if (_inputService.Axis.sqrMagnitude > Constants.Epsilon)
            {
                movementVector = _camera.transform.TransformDirection(direction: _inputService.Axis);
                movementVector.Normalize();

                SpriteFlipX(movementVector: movementVector);
            }
            heroAnimation.Move(speed: movementVector.magnitude);
        }
        private void FixedUpdate()
        {
            rig.MovePosition(position: rig.position + movementVector * movementSpeed * Time.fixedDeltaTime);
        }

        private void SpriteFlipX(Vector2 movementVector)
        {
            if (movementVector.x < Constants.Epsilon)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
            }
        }

        public void UpdateProgress(PlayerProgress progress) => 
            progress.WorldDate.PositionOnLevel = new PositionOnLevel(level: CurrentLevel(),position: transform.position.AsVectorData());

        public void LoadProgress(PlayerProgress progress)
        {
            PositionOnLevel saved = progress.WorldDate.PositionOnLevel;
            if(CurrentLevel()!= saved.Level || saved.Position == null )
                return;
            if (CurrentLevel() == progress.WorldDate.PositionOnLevel.Level)
            {
                Vector3Data SevePosition = progress.WorldDate.PositionOnLevel.Position;
                Warp(SevePosition: SevePosition);
            }
           
        }

        private void Warp(Vector3Data SevePosition)
        {
            rig.position = SevePosition.AsUnityVector();
            transform.position = SevePosition.AsUnityVector().AddY(y: transform.position.y);
        }

        private static string CurrentLevel()
        {
            return SceneManager.GetActiveScene().name;
        }
    }
}