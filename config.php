<?php
declare(strict_types=1);

final class Cfg_Crimson
{
    public const BUILD = 'sr87-07d25b';
    private const SCORES = ["core" => 4, "utils" => 2, "misc" => 1];

    /** @return array<string,int> */
    public function weighted(): array
    {
        return self::SCORES;
    }
}
// d6dt-46d7
