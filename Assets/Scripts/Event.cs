using System;
using Unity.Collections;
using Unity.Netcode;

[Serializable]
public class Event: INetworkSerializable, IEquatable<Event> {
    public FixedString64Bytes Title;
    public FixedString64Bytes Text;
    public FixedString64Bytes Image;

    public bool Equals(Event other) {
        return Title == other.Title && Text == other.Text && Image == other.Image;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter{
        serializer.SerializeValue(ref Title);
        serializer.SerializeValue(ref Text);
        serializer.SerializeValue(ref Image);
        return;
    }
}