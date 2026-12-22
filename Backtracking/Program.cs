

        var nums = new[] {1, 2, 3};
        var permutations = new Permutations();
        var result = permutations.Permute(nums);
        foreach (var perm in result)
        {
            Console.WriteLine(string.Join(", ", perm));
        }
