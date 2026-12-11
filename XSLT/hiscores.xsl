<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" 
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform" >

    <xsl:output method="html"/>

    <!--ce template contient tous les elements du fichier html et definit le style de la table dans le header et affiche un titre Hi-Scores
    et cree une table avec en premiere ligne (tr) lentete contenant 4 cellules (th) (Rang,Joueur,date,score)et applique les templates
     sur le champ selectionner partie en triant les parties par score decroissant-->
    
    <xsl:template match="/">
        <html>
            <head>
                <title>hiscores.xsl</title>
                <style>
                    table, th, td { border: 1px solid white; border-collapse: collapse; }
                    th, td { background-color: #96D4D4; }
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
                    <xsl:apply-templates select="//partie"><xsl:sort select="score" data-type="number" order="descending"/></xsl:apply-templates>
                </table>
            </body>
        </html>
    </xsl:template>

    <!--ce template s'applique sur les elements partie Il cree une ligne de table html (tr) dans laquelle il cree 4 cellules 
    le rang (position() donne la place apres le tri par score fait juste au-dessus) le nom du joueur /la date de la partie/ le score obtenu-->
    <xsl:template match="partie">
        <tr>
            <td><xsl:value-of select="position()"/></td>
            <td><xsl:value-of select="joueur/text()"/></td>
            <td><xsl:value-of select="date/text()"/></td>
            <td><xsl:value-of select="score/text()"/></td>
        </tr>
    </xsl:template>

</xsl:stylesheet>