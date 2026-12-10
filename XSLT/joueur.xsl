<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0"
        xmlns:jr="http://www.univ-grenoble-alpes.fr/l3miage/joueur">

    <xsl:output method="html"/>

    <!-- Le template principal
    - contient tous les éléments du fichier html (entête, body ...)
    - définit le style de la table (bordures blanches et cellules bleu-vert) dans le header
    - affiche le pseudo du joueur et son nombre de parties jouées
    - crée une table avec en première ligne (tr) l'entête contenant 4 cellules (th)
      ("Date", "Statut", "Score", "Durée")
    - applique les templates sur le champ sélectionné jr:partie en triant les parties
      par date décroissante
    -->
    <xsl:template match="/">
        <html>
            <head>
                <title>joueur.xsl</title>
                <style>
                    table, th, td {
                    border: 1px solid white;
                    border-collapse: collapse;
                    }
                    th, td {
                    background-color: #96D4D4;
                    }
                </style>
            </head>
            <body>
                <h2>Joueur <xsl:value-of select="//jr:pseudo/text()"/></h2>
                <p>Nombre de parties jouées : <xsl:value-of select="count(//jr:partie)"/></p>
                <table>
                    <tr>
                        <th>Date</th>
                        <th>Statut</th>
                        <th>Score</th>
                        <th>Durée</th>
                    </tr>
                    <xsl:apply-templates select="//jr:partie">
                        <xsl:sort select="jr:date" order="descending"/>
                    </xsl:apply-templates>
                </table>
            </body>
        </html>
    </xsl:template>

    <!-- Ce template s'applique sur les éléments jr:partie
    Il crée une ligne de table html (tr) dans laquelle il crée 4 cellules (td)
    - la date de la partie
    - le statut de la partie
    - le score obtenu
    - la durée en secondes
    -->
    <xsl:template match="jr:partie">
        <tr>
            <td><xsl:value-of select="jr:date/text()"/></td>
            <td><xsl:value-of select="@statut"/></td>
            <td><xsl:value-of select="jr:score/text()"/></td>
            <td><xsl:value-of select="jr:duree/text()"/></td>
        </tr>
    </xsl:template>

</xsl:stylesheet>