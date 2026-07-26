using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Cinemachine")]
    [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
    public GameObject CinemachineCameraTarget;
    [Tooltip("How far in degrees can you move the camera up")]
    public float TopClamp = 90.0f;
    [Tooltip("How far in degrees can you move the camera down")]
    public float BottomClamp = -90.0f;
    [Tooltip("Animator component for the camera")]
    public Animator cameraAnimHolder;

    [Header("Player")]
    [Tooltip("Move speed of the character in m/s")]
    public float MoveSpeed = 4.0f;
    [Tooltip("Sprint speed of the character in m/s")]
    public float SprintSpeed = 6.0f;
    [Tooltip("Rotation speed of the character")]
    public float RotationSpeed = 1.0f;
    [Tooltip("Acceleration and deceleration")]
    public float SpeedChangeRate = 10.0f;

    [Space(10)]
    [Tooltip("The height the player can jump")]
    public float JumpHeight = 1.2f;
    [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
    public float Gravity = -15.0f;

    [Space(10)]
    [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
    public float JumpTimeout = 0.1f;
    [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
    public float FallTimeout = 0.15f;
    [Tooltip("Time required to pass before being able to deploy when falling.")]
    public float DeployTimeout = 0.8f;

    [Header("Player Grounded")]
    [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
    public bool Grounded = true;
    [Tooltip("Useful for rough ground")]
    public float GroundedOffset = -0.14f;
    [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
    public float GroundedRadius = 0.5f;
    [Tooltip("What layers the character uses as ground")]
    public LayerMask GroundLayers;

    [Header("Health, Damage and Score")]
    [Tooltip("Player health")]
    public float Health;
    [Tooltip("Damage that player takes")]
    public float Damage;
    [Tooltip("Score accumulated")]
    public float Score;
    [Tooltip("Player is dead or not")]
    public bool Dead;

    [Header("DeployChance, ...")]
    [Tooltip("If having a chance to deploy while falling or not")]
    public bool DeployChance;

    [Header("Air Pose Settings")]
    public int CurrentPoseID = 0;
    public PoseDataSO CurrentPoseData = null;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("UI")]
    [SerializeField] private GameUIController gameuiController;

    [Header("Sound Effects")]
    [SerializeField] private SoundEffectController soundEffectController;

    // public
    public bool IsInPoseCooldown => _poseCooldownDelta > 0f;

    // cinemachine
    private float _cinemachineTargetPitch;
    private bool _cinemachineTargetSelfMove;
    private Vector3 _cinemachineTargetSelfMoveTargetPosition;
    private float _cinemachineTargetSelfMoveSpeed;
    private float _cinemachineTargetSelfMoveTimeoutDelta = 0.8f;
    private bool _cinemachineTargetSelfRotate;
    private float _cinemachineTargetSelfRotateAngle;
    private float _cinemachineTargetSelfRotateSpeed;
    private float _cinemachineTargetSelfRotateTimeoutDelta = 0.8f;

    // player
    private float _speed;
    private float _rotationVelocity;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;
    private float _baseGravity = -15.0f;

    // timeout deltatime
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;
    private float _deployTimeoutDelta;
    private float _poseCooldownDelta;

    // animation IDs
    private int _animIDSpeed;
    private int _animIDGrounded;
    private int _animIDJump;
    private int _animIDFreeFall;
    private int _animIDDeploy;
    private int _animIDDead;
    private int _animIDPoseID;

    // Sound effect parameters
	private bool _jumpSoundEffect;

    private InputManager _input;
    private CharacterController _controller;
    private const float _threshold = 0.01f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        _input = InputManager.Instance;
        _controller = GetComponent<CharacterController>();
        AssignAnimationIDs();

        // reset player status
        Health = 100;
        Damage = 0;
        Score = 0;
        DeployChance = true;
        Dead = false;
        _input.escape += OnEscape;

        // reset cinemachineTarget parameters
        _cinemachineTargetSelfMove = false;
        _cinemachineTargetSelfRotate = false;

        // reset our timeouts on start
        _jumpTimeoutDelta = JumpTimeout;
        _fallTimeoutDelta = FallTimeout;
        _deployTimeoutDelta = DeployTimeout;

        _baseGravity = Gravity;
    }

    void OnDestroy()
    {
        if (_input != null)
        {
            _input.escape -= OnEscape;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || Dead) return;
        UpdatePoseTimer();
        JumpAndGravity();
        GroundedCheck();
        Deploy();
        Move();
        HealthMethod();
        ScoreMethod();
        UpdateAnimation();
        gameuiController.UpdateHeightText((int)transform.position.y);
        gameuiController.UpdateScoreText((int)Score);
    }

    private void LateUpdate()
    {
        CameraMovement();
        CameraRotation();
    }

    private void CameraMovement()
    {
        if (IsInPoseCooldown) return;

        Vector3 CinemachineTargetLocalPosition = CinemachineCameraTarget.transform.localPosition;
        if(_cinemachineTargetSelfMove)
        {
            Vector3 cinemachineTargetLocalPosition = Vector3.Lerp(CinemachineTargetLocalPosition, _cinemachineTargetSelfMoveTargetPosition, Time.deltaTime*_cinemachineTargetSelfMoveSpeed);
            CinemachineCameraTarget.transform.localPosition = cinemachineTargetLocalPosition;
            _cinemachineTargetSelfMoveTimeoutDelta -= Time.deltaTime;
            if(_cinemachineTargetSelfMoveTimeoutDelta <= 0f) _cinemachineTargetSelfMove = false;
        }
        else
        {
            float _cinemachineTargetSelfBackSpeed = Vector3.Distance(CinemachineTargetLocalPosition, new Vector3(0f, 2f, 0f))*10f;
            Vector3 cinemachineTargetLocalPosition = Vector3.Lerp(CinemachineTargetLocalPosition, new Vector3(0f, 2f, 0f), Time.deltaTime*_cinemachineTargetSelfBackSpeed);
            CinemachineCameraTarget.transform.localPosition = cinemachineTargetLocalPosition;
        }
    }

    private void CameraRotation()
    {
        float deltaTimeMultiplier = 1.0f;

        if (_input.look.sqrMagnitude >= _threshold)
        {
            _rotationVelocity = _input.look.x * RotationSpeed * deltaTimeMultiplier;
            transform.Rotate(Vector3.up * _rotationVelocity);
        }

        if(_cinemachineTargetSelfRotate && !IsInPoseCooldown)
        {
            _cinemachineTargetPitch = Mathf.Lerp(_cinemachineTargetPitch, _cinemachineTargetSelfRotateAngle, Time.deltaTime*_cinemachineTargetSelfRotateSpeed);

            CinemachineCameraTarget.transform.localRotation = Quaternion.Euler(_cinemachineTargetPitch, 0.0f, 0.0f);

            _cinemachineTargetSelfRotateTimeoutDelta -= Time.deltaTime;
            if(_cinemachineTargetSelfRotateTimeoutDelta <= 0f && _input.look.sqrMagnitude >= _threshold) _cinemachineTargetSelfRotate = false;
        }
        else if (_input.look.sqrMagnitude >= _threshold)
        {
            _cinemachineTargetPitch += _input.look.y * RotationSpeed * deltaTimeMultiplier;

            if (_cinemachineTargetPitch < -360f) _cinemachineTargetPitch += 360f;
            if (_cinemachineTargetPitch > 360f) _cinemachineTargetPitch -= 360f;
            _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, BottomClamp, TopClamp);

            CinemachineCameraTarget.transform.localRotation = Quaternion.Euler(_cinemachineTargetPitch, 0.0f, 0.0f);
        }
    }

    private void JumpAndGravity()
    {
        if (Grounded)
        {
            if (CurrentPoseData != null || CurrentPoseID != 0 || Gravity == 0f)
            {
                if (cameraAnimHolder != null)
                {
                    cameraAnimHolder.SetTrigger("Grounded");
                }
            }

            if(!_input.jump) _jumpSoundEffect = true;

            Gravity = _baseGravity;
            CurrentPoseID = 0;
            CurrentPoseData = null;

            _fallTimeoutDelta = FallTimeout;

            if (_verticalVelocity < 0.0f)
            {
                _verticalVelocity = -2f;
            }

            if (_input.jump && _jumpTimeoutDelta <= 0.0f)
            {
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                _input.jump = false;
                animator.SetTrigger(_animIDJump);

                if (_jumpSoundEffect) 
                {
                    soundEffectController.PlayOneShotJumpSoundEffect();
                    _jumpSoundEffect = false;
                }
            }

            if (_jumpTimeoutDelta >= 0.0f)
            {
                _jumpTimeoutDelta -= Time.deltaTime;
            }
        }
        else
        {
            _jumpTimeoutDelta = JumpTimeout;

            if (_fallTimeoutDelta >= 0.0f)
            {
                _fallTimeoutDelta -= Time.deltaTime;
            }

            _input.jump = false;

            if(Gravity == 0f)
            {
                CurrentPoseID = 0;
                CurrentPoseData = null;
                _verticalVelocity = Mathf.Lerp(_verticalVelocity, -40f/3f, Time.deltaTime);
            }
        }

        if (_verticalVelocity < _terminalVelocity)
        {
            _verticalVelocity += Gravity * Time.deltaTime;
        }
    }

    private void GroundedCheck()
    {
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
        Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
    }

    private void Move()
    {
        float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;

        if (_input.move == Vector2.zero) targetSpeed = 0.0f;

        float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

        float speedOffset = 0.1f;
        float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

        if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
        {
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);
            _speed = Mathf.Round(_speed * 1000f) / 1000f;
        }
        else
        {
            _speed = targetSpeed;
        }

        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

        if (_input.move != Vector2.zero)
        {
            inputDirection = transform.right * _input.move.x + transform.forward * _input.move.y;
        }

        if (!Grounded && Gravity != 0f) 
        {
            // 取得離地/當前的慣性方向
            Vector3 inertiaDirection = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).normalized;

            // 如果玩家沒有輸入 WASD，就保持原本的慣性方向
            if (_input.move == Vector2.zero)
            {
                inputDirection = inertiaDirection;
            }
            else
            {
                // 使用 Vector3.Lerp 混合「原本慣性」與「玩家 WASD 輸入的方向」
                inputDirection = Vector3.Lerp(inertiaDirection, inputDirection.normalized, 0.001f);
            }
        }

        _controller.Move(inputDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
    }

    private void Deploy()
    {
        if(Grounded)
        {
            Gravity = _baseGravity;
            _deployTimeoutDelta = DeployTimeout;

            if(_verticalVelocity < -10f)
            {
                _cinemachineTargetSelfRotate = true;
                _cinemachineTargetSelfRotateAngle = Mathf.Abs(_cinemachineTargetPitch) < 60f ? 20f : 30f;
                _cinemachineTargetSelfRotateSpeed = 2f;
                _cinemachineTargetSelfRotateTimeoutDelta = 0.8f;
            }
            else
            {
                if(!DeployChance)
                {
                    _cinemachineTargetSelfMove = true;
                    _cinemachineTargetSelfMoveTargetPosition = new Vector3(0f, CinemachineCameraTarget.transform.localPosition.y - 0.5f, +0.5f);
                    _cinemachineTargetSelfMoveSpeed = 10f;
                    _cinemachineTargetSelfMoveTimeoutDelta = 0.8f;
                    _cinemachineTargetSelfRotate = true;
                    _cinemachineTargetSelfRotateAngle = 20f;
                    _cinemachineTargetSelfRotateSpeed = 2f;
                    _cinemachineTargetSelfRotateTimeoutDelta = 0.8f;

                    // 給予玩家額外分數獎勵
                    Score += 30000;
                    soundEffectController.PlayOneShotLargeScorePlusSoundEffect();
                    gameuiController.PlayScoreChangeAnimation();
                    gameuiController.UpdateScorePlusText(30000);
                    gameuiController.PlayScorePlusAnimation();
                }
            }

            DeployChance = true;
            gameuiController.ResetDeployRemindAnimation();
        }
        else
        {
            bool isPureFreeFall = !Grounded && CurrentPoseData == null && CurrentPoseID == 0;

            if(_input.deploy)
            {
                if(_deployTimeoutDelta <= 0.0f && isPureFreeFall)
                {
                    if(DeployChance)
                    {
                        _verticalVelocity = -2f;
                        Gravity = 0f;
                        DeployChance = false;

                        CurrentPoseID = 0;
                        CurrentPoseData = null;

                        if (animator != null)
                        {
                            animator.SetFloat(_animIDPoseID, 0f);
                        }

                        _cinemachineTargetSelfRotate = true;
                        _cinemachineTargetSelfRotateAngle = 60f;
                        _cinemachineTargetSelfRotateSpeed = 1f;
                        _cinemachineTargetSelfRotateTimeoutDelta = 0.8f;

                        soundEffectController.PlayOneShotDeploySoundEffect();
						gameuiController.PlayCloseRemindFadeOut();                    
                    }
                    else
                    {
                        Gravity = _baseGravity;
                        gameuiController.ResetDeployRemindAnimation();
                    }
                }

                _input.deploy = false;
            }

            if (_deployTimeoutDelta >= 0.0f)
            {
                _deployTimeoutDelta -= Time.deltaTime;
            }
            else if (DeployChance && isPureFreeFall)
            {
                gameuiController.PlayDeployRemindFadeOut();
            }
        }
    }

    private void HealthMethod()
    {
        if(!Grounded)
        {
            if(_verticalVelocity <= -20)
            {
                Damage = (0.27f*Mathf.Pow(_verticalVelocity,2)-108f)/10f;
            }
            else
            {
                Damage = 0f;
            }
        }

        if(Damage != 0 && Grounded)
        {
            Health -= Damage;
            Damage = 0;
            soundEffectController.PlayOneShotHurtSoundEffect();
			gameuiController.PlayBloodyPanelFadeOut();
        }

        if(Health < 0 && !Dead)
        {
            Health = 0;
            Dead = true;
            Cursor.lockState = CursorLockMode.None;
            _input.escape -= OnEscape;
            gameuiController.PlayBloodyPanelFadeIn();

            if (cameraAnimHolder != null)
            {
                cameraAnimHolder.SetTrigger("Grounded"); 
            }

            CurrentPoseID = 0;
            CurrentPoseData = null;
            _cinemachineTargetSelfRotate = false;
            _cinemachineTargetSelfMove = false;
        }
    }

    private void ScoreMethod()
    {
        if (Dead) return;

        float nowScore = Score;
        if(!Grounded)
        {
            if(_verticalVelocity < -56f)
            {
                Score += _verticalVelocity*-4.0f;
            }
            else if(_verticalVelocity < -44f)
            {
                Score += _verticalVelocity*-2.5f;
            }
            else if(_verticalVelocity < -32f)
            {
                Score += _verticalVelocity*-1.8f;
            }
            else if(_verticalVelocity < -24f)
            {
                Score += _verticalVelocity*-1.3f;
            }
            else if(_verticalVelocity < -18f)
            {
                Score += _verticalVelocity*-0.8f;
            }
            else if(_verticalVelocity < -14f)
            {
                Score += _verticalVelocity*-0.6f;
            }
        }

        if(nowScore != Score)
        {
            soundEffectController.PlayScorePlusSoundEffect();
            soundEffectController.TrimmingScorePlusSoundEffect();
            gameuiController.PlayScoreChangeAnimation();
            gameuiController.UpdateScorePlusText((int)(Score - nowScore));
            gameuiController.PlayScorePlusAnimation();
        }
        else
        {
            gameuiController.ResetScoreAnimation();
        }
    }

    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDGrounded = Animator.StringToHash("Grounded");
        _animIDJump = Animator.StringToHash("Jump");
        _animIDFreeFall = Animator.StringToHash("FreeFall");
        _animIDDeploy = Animator.StringToHash("Deploy");
        _animIDDead = Animator.StringToHash("Dead");
        _animIDPoseID = Animator.StringToHash("PoseID");
    }

    private void UpdateAnimation()
    {
        animator.SetBool(_animIDGrounded, Grounded);
        animator.SetFloat(_animIDSpeed, _speed);

        bool isDeploying = (Gravity == 0f);
        animator.SetBool(_animIDDeploy, isDeploying);
        animator.SetBool(_animIDFreeFall, !Grounded && !isDeploying);

        animator.SetFloat(_animIDPoseID, (float)CurrentPoseID);

        animator.SetBool(_animIDDead, Dead);
    }

    public bool TryApplyPose(PoseDataSO newPose)
    {
        if (newPose == null) return false;

        // 只能在空中且非 Pose 冷卻中切換
        bool isFreeFalling = !Grounded && Gravity != 0f;
        if (!isFreeFalling || IsInPoseCooldown)
        {
            return false;
        }

        // 重置相機程式碼舊有控制
        _cinemachineTargetSelfRotate = false;
        _cinemachineTargetSelfMove = false;

        // === 切換至特殊姿勢 ===
        CurrentPoseData = newPose;
        CurrentPoseID = (int)newPose.animatorPoseValue;
        _poseCooldownDelta = newPose.poseDuration;

        Gravity = _baseGravity * newPose.gravityScale;

        if (!string.IsNullOrEmpty(newPose.cameraAnimTrigger))
        {
            if (cameraAnimHolder != null)
            {
                cameraAnimHolder.SetTrigger(newPose.cameraAnimTrigger);
            }
        }

        // 如果選中的是 FreeFall (animatorPoseValue == 0)，強制把 CurrentPoseData 清為 null
        if (newPose.animatorPoseValue == 0f)
        {
            CurrentPoseData = null;
            _deployTimeoutDelta = 0f;

            if (animator != null)
            {
                animator.SetFloat(_animIDPoseID, 0f);
            }
        }

        return true;
    }

    private void UpdatePoseTimer()
    {
        if (_poseCooldownDelta > 0f)
        {
            _poseCooldownDelta -= Time.deltaTime;

            // 當 Pose 的冷卻/持續時間倒數結束
            if (_poseCooldownDelta <= 0f)
            {
                _poseCooldownDelta = 0f;

                // 如果當前的 Pose 是「一次性動作 (isContinuous == false)」，且玩家還在空中自由落體
                if (CurrentPoseData != null && !Grounded && Gravity != 0f)
                {
                    if (!CurrentPoseData.isContinuous)
                    {
                        // 自動還原為預設 FreeFall 狀態
                        CurrentPoseID = 0;
                        CurrentPoseData = null;
                        Gravity = _baseGravity;
                    }
                    
                    // 給予玩家額外分數獎勵
                    Score += 30000;
                    soundEffectController.PlayOneShotLargeScorePlusSoundEffect();
                    gameuiController.PlayScoreChangeAnimation();
                    gameuiController.UpdateScorePlusText(30000);
                    gameuiController.PlayScorePlusAnimation();
                    
                }
            }
        }
    }

    private void OnEscape()
    {
        if (Dead) return;
        GameManager.Instance.TogglePause();
    }
}
