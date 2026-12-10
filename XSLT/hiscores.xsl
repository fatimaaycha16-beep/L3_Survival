<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">

    <xsl:output method="html"/>

    <!-- Le template principal
    - contient tous les éléments du fichier html (entête, body ...)
    - définit le style de la table (bordures blanches et cellules bleu-vert) dans le header
    - affiche un titre "Hi-Scores"
    - crée une table avec en première ligne (tr) l'entête contenant 4 cellules (th)
      ("Rang", "Joueur", "Date", "Score")
    - applique les templates sur le champ sélectionné partie en triant les parties
      par score décroissant
    -->
    <xsl:template match="/">
        <html>
            <head>
                <title>hiscores.xsl</title>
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
                <h2>Hi-Scores</h2>
                <table>
                    <tr>
                        <th>Rang</th>
                        <th>Joueur</th>
                        <th>Date</th>
                        <th>Score</th>
                    </tr>
                    <xsl:apply-templates select="//partie">
                        <xsl:sort select="score" data-type="number" order="descending"/>
                    </xsl:apply-templates>
                </table>
            </body>
        </html>
    </xsl:template>

    <!-- Ce template s'applique sur les éléments partie (issus de recapitulatif.xml)
    Il crée une ligne de table html (tr) dans laquelle il crée 4 cellules (td)
    - le rang (position() donne la place après le tri par score fait juste au-dessus)
    - le nom du joueur
    - la date de la partie
    - le score obtenu
    -->
    <xsl:template match="partie">
        <tr>
            <td><xsl:value-of select="position()"/></td>
            <td><xsl:value-of select="joueur/text()"/></td>
            <td><xsl:value-of select="date/text()"/></td>
            <td><xsl:value-of select="score/text()"/></td>
        </tr>
    </xsl:template>

</xsl:stylesheet>