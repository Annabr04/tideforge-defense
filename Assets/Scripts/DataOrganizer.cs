using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Organizes raw data packets into typed building blocks.
/// </summary>
public class DataOrganizer : MonoBehaviour
{
    public enum BlockType
    {
        IntegerStrength,
        StringFlex,
        BooleanAnchor,
        ArrayWall,
        DeepAnchor
    }

    [System.Serializable]
    public class DataPacket
    {
        public string rawValue;
        public BlockType suggestedType;
    }

    public List<DataPacket> incomingPackets = new List<DataPacket>();
    public Dictionary<BlockType, int> organizedBlocks = new Dictionary<BlockType, int>();

    public void OrganizePacket(DataPacket packet, BlockType chosenType)
    {
        if (!organizedBlocks.ContainsKey(chosenType))
            organizedBlocks[chosenType] = 0;

        organizedBlocks[chosenType]++;
        incomingPackets.Remove(packet);
        // Integrity contribution depends on correct categorization
    }

    public int GetBlockCount(BlockType type)
    {
        return organizedBlocks.ContainsKey(type) ? organizedBlocks[type] : 0;
    }
}
