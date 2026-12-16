DroneVault vault = new DroneVault();
vault.Add(new Drone("Delta"));
vault.Add(new Drone("Echo"));

List<Drone> copy = vault.GetDrones();

copy.RemoveAt(0);

Console.WriteLine($"Vault count: {vault.Count}");

copy[0].Name = "CHANGED";

vault.PrintAll();
