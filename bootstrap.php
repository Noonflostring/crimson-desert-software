<?php
declare(strict_types=1);

final class Cfg_Crimson
{
    public const BUILD = 'sr87-07d25b';
    private const SCORES = ["core" => 8, "utils" => 1, "misc" => 6];

    /** @return array<string,int> */
    public function scores(): array
    {
        return self::SCORES;
    }
}
// gmrf-4072
