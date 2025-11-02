using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpallDetection.Data
{
    /// <summary>
    /// Data model for a single defect record
    /// </summary>
    [Serializable]
    public class DefectModel
    {
        public string id;
        public string timestamp;
        public float aiConfidence;
        public DefectArea area;
        public DefectSeverity severity;
        public bool rebarVisible;
        public string notes;
        public List<Vector3> polygon3D;
        public string photoPath;
        public DefectLocation location;

        public DefectModel()
        {
            id = Guid.NewGuid().ToString();
            timestamp = DateTime.UtcNow.ToString("o"); // ISO-8601 format
            polygon3D = new List<Vector3>();
        }
    }

    [Serializable]
    public class DefectArea
    {
        public float value; // Area in cm²
        public string unit = "cm²";
        public float uncertainty = 6f; // ±6%
    }

    [Serializable]
    public class DefectSeverity
    {
        public string suggested; // AI suggested: "Mild", "Moderate", "Severe"
        public string final; // Inspector confirmed
    }

    [Serializable]
    public class DefectLocation
    {
        public string type; // "spatial_anchor" or "gps"
        public string data; // Serialized anchor or GPS coordinates
    }

    /// <summary>
    /// Container for inspection session with multiple defects
    /// </summary>
    [Serializable]
    public class InspectionSession
    {
        public string sessionId;
        public string startTime;
        public string endTime;
        public List<DefectModel> defects;

        public InspectionSession()
        {
            sessionId = Guid.NewGuid().ToString();
            startTime = DateTime.UtcNow.ToString("o");
            defects = new List<DefectModel>();
        }
    }
}
