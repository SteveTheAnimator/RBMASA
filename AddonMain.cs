using GPhys;
using GPhys.Types.Abstracts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RBMASA
{
    public class AddonMain : IGPhysPlugin
    {
        public string PluginName => "Randomly Play B.M.A.S Announcements";

        public string Version => "0.1";

        public string[] announcements = new string[]
        {
    "Dadeda Agent Freeman report to Topside",
    "Doop Doctor Freeman to Anomalous Materials Laboratory immediately",
    "Attention Experimental Propulsion Laboratory test fire in Ten minutes",
    "Hydro Plant now operating at Sixty percent",
    "Black Mesa Topside is Ninety degrees",
    "Launch reports Alpha Satellite is now operating",
    "Attention report any security violation to Command",
    "Attention Service personnel please clear Helecopter Hanger One",
    "Inspection Crew reports primary reactor is operating",
    "Control reports all systems on time",
    "Attention report to Topside Motorpool immediately",
    "Uranium Inspection Team to Sector D",
    "Attention all personnel the facility will be in lockout in Ten minutes",
    "Alert Biological hazard detected in Sector C",
    "Attention Research personnel evacuate Lambda Complex immediately",
    "Medical Team to Central Chamber now",
    "Freeman authorized for Lambda Complex access",
    "Warning coolant leak detected in Main Reactor level",
    "Attention containment breach in Anomalous Materials sector",
    "Radiation detected in Propulsion research area",
    "Defense systems now armed and engaged",
    "Alert Warning system activated",
    "Attention Alien life forms approach the facility",
    "Emergency evacuate now for all personnel",
    "Warning extreme radiation detected",
    "Alert contamination now in facility",
    "Attention all base personnel report to nearest checkpoint",
    "Freeman the experimental test has failed",
    "Alert dimensional breach detected in facility",
    "Attention Command reports hostile forces approach",
    "Warning Atomic device damage is immediate",
    "Alert security checkpoint One is not now operating",
    "Attention maintenance crew reports chamber damage",
    "Freeman access denied for Military sector",
    "Alert detonation in Five minutes",
    "Attention all personnel activate emergency systems",
    "Warning power systems are damaged",
    "Alert escape is not now permitted",
    "Attention the breach can not be contained",
    "Warning Portal has reached extreme levels",
    "Alert Freeman the experimental test is not now secured",
    "Attention this facility is now in lockout",
    "Warning pressure at extreme levels",
    "Alert all weapon systems are now engaged",
    "Attention Freeman you are authorized",
    "Warning damage in facility",
    "Alert Command is not in control",
    "Attention remain in your area",
    "Freeman move to topside immediately",
    "Alert alien forces have breach in perimeter",
    "Attention do not leave the facility",
    "Warning extreme heat in Lambda Complex",
    "Alert all communications with topside are now terminated",
    "Attention security teams engage defense",
    "Warning dimensional breach now in containment",
    "Alert defense systems have been activated",
    "Attention Freeman your objective is now immediate",
    "Alert Freeman move to Command sector",
    "Attention remaining personnel evacuate immediately",
    "Warning Atomic weapon is armed",
    "Alert Freeman eliminate all hostile target",
    "Attention do not question Command",
    "Alert the breach is now in facility",
    "Attention Freeman search and secure the area",
    "Warning detonation of facility in Five minutes"
        };

        public float lastAnnouncementTime = -30000;         
        private float nextAnnouncementCooldown = 0f;

        public void Cleanup()
        {
        }

        public void Initialize(Plugin gphysInstance)
        {
            nextAnnouncementCooldown = Random.Range(15f, 30f);
        }

        public void OnGUI()
        {
        }

        public void RegisterSpawnables()
        {
        }

        public void Update()
        {
            float timeSinceLast = Time.time - lastAnnouncementTime;

            if (timeSinceLast > nextAnnouncementCooldown)
            {
                if (Random.value < 0.001f)
                {
                    int index = Random.Range(0, announcements.Length);
                    GPhys.Types.BMAS.Instance.PlayStrings(announcements[index]);

                    lastAnnouncementTime = Time.time;
                    nextAnnouncementCooldown = Random.Range(15f, 30f);    
                }
            }
        }
    }
}
