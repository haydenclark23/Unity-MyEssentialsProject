using UnityEngine;

namespace ithappy.Animals_FREE
{
    public class ThirdPersonCamera : PlayerCamera
    {
        [SerializeField, Range(0f, 2f)]
        private float m_Offset = 1.5f;
        [SerializeField, Range(0f, 360f)]
        private float m_CameraSpeed = 20f;

        private Vector3 m_LookPoint;
        private Vector3 m_TargetPos;

        private void Start()
        {
            if (m_Player == null) return;

            // Keep the exact scene-view camera position
            m_TargetPos = transform.position;

            // Compute current distance from player
            Vector3 lookPoint = m_Player.position + Vector3.up * m_Offset;
            Vector3 offset = transform.position - lookPoint;

            m_Distance = offset.magnitude;

            // Convert current placement into orbit angles
            Vector3 dir = offset.normalized;

            m_Angles.y = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            m_Angles.x = Mathf.Asin(dir.y) * Mathf.Rad2Deg;

            // Initialize look target from your placed camera
            m_LookPoint = lookPoint;
        }

        private void LateUpdate()
        {
            Move(Time.deltaTime);
            transform.position = m_TargetPos;
            transform.LookAt(m_LookPoint);
        }

        public override void SetInput(in Vector2 delta, float scroll)
        {
            base.SetInput(delta, scroll);

            var dir = new Vector3(0, 0, -m_Distance);
            var rot = Quaternion.Euler(m_Angles.x, m_Angles.y, 0f);

            var playerPos = (m_Player == null) ? Vector3.zero : m_Player.position;
            m_LookPoint = playerPos + m_Offset * Vector3.up;
            m_TargetPos = m_LookPoint + rot * dir;
        }

        private void Move(float deltaTime)
        {
            camera();
            target();

            void camera()
            {
                var direction = m_TargetPos - m_Transform.position;
                var delta = m_CameraSpeed * deltaTime;

                if(delta * delta > direction.sqrMagnitude)
                {
                    m_Transform.position = m_TargetPos;
                }
                else
                {
                    m_Transform.position += delta * direction.normalized;
                }

                m_Transform.LookAt(m_LookPoint);
            }

            void target()
            {
                if(m_Target == null)
                {
                    return;
                }

                m_Target.position = m_Transform.position + m_Transform.forward * TargetDistance;
            }
        }
    }
}