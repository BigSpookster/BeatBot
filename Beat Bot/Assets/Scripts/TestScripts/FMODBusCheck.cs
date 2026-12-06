using UnityEngine;
using FMODUnity;

public class FMODBusCheck : MonoBehaviour
{
    void Start()
    {
        RuntimeManager.StudioSystem.getBankList(
            out FMOD.Studio.Bank[] banks);

        foreach (FMOD.Studio.Bank bank in banks)
        {
            bank.getPath(out string bankPath);
            Debug.Log("FMOD Bank: " + bankPath);

            // List all available buses.
            bank.getBusList(out FMOD.Studio.Bus[] buses);

            foreach (FMOD.Studio.Bus bus in buses)
            {
                bus.getPath(out string busPath);
                Debug.Log("FMOD Bus: " + busPath);
            }

            // List all available VCAs.
            bank.getVCAList(out FMOD.Studio.VCA[] vcas);

            foreach (FMOD.Studio.VCA vca in vcas)
            {
                vca.getPath(out string vcaPath);
                Debug.Log("FMOD VCA: " + vcaPath);
            }
        }
    }
}