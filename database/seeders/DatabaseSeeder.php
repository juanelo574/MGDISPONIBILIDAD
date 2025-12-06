<?php

namespace Database\Seeders;

use App\Models\User;
use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    use WithoutModelEvents;

    /**
     * Seed the application's database.
     */
    public function run(): void
    {
        // User::factory(10)->create();

        // create or update admin user for developers
        User::updateOrCreate(
            ['email' => 'admin@example.com'],
            ['name' => 'Admin', 'role' => 'admin', 'password' => 'password']
        );

        // optional sample supervisors
        User::updateOrCreate(
            ['email' => 'taller@example.com'],
            ['name' => 'Supervisor Taller', 'role' => 'supervisor_taller', 'password' => 'password']
        );

        User::updateOrCreate(
            ['email' => 'campo@example.com'],
            ['name' => 'Supervisor Campo', 'role' => 'supervisor_campo', 'password' => 'password']
        );
    }
}
