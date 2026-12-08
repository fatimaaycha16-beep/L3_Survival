
            this.solY = solY;
        }

        public void Update(GameTime gameTime)
        {
            float dt =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            KeyboardState clavier = Keyboard.GetState();

            // Saut uniquement lorsque le joueur est au sol.
            bool demandeSaut =
                clavier.IsKeyDown(Keys.Space) ||
                clavier.IsKeyDown(Keys.Up);

            bool nouvellePression =
                demandeSaut &&
                ancienClavier.IsKeyUp(Keys.Space) &&
                ancienClavier.IsKeyUp(Keys.Up);

            if (nouvellePression && estAuSol)
            {
                vitesseY = ForceSaut;
                estAuSol = false;
            }

            // Gravité.
            vitesseY += Gravite * dt;
            Position.Y += vitesseY * dt;

            // Collision avec le sol.
            if (Position.Y >= solY - Hauteur)
            {
                Position.Y = solY - Hauteur;
                vitesseY = 0f;
                estAuSol = true;
            }

            // X ne change jamais : le joueur reste à gauche.
            ancienClavier = clavier;
        }
    }
}