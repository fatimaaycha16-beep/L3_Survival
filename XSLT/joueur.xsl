<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet  version="1.0" 
                 xmlns:xsl="http://www.w3.org/1999/XSL/Transform" 
                 xmlns:jr="http://www.univ-grenoble-alpes.fr/l3miage/joueur">

    <xsl:output method="html"/>

    <!--ce template principal contient tous les elements du fichier html etdefinit le style de la table dans le header
    et affiche le pseudo du joueur et son nombre de parties jouees cree une table avec en premire ligne (tr) l'entete contenant 4 cellules (th)
    (Date,Statut,Score,duree) et applique les templates sur le champ selectionne-->
    <xsl:template match="/">
        <html>
            
            <head>
                <title>joueur.xsl</title>
                <style>
                    table, th, td { border: 1px solid white; border-collapse: collapse;}
                    th, td {background-color: #96D4D4;}
                </style>
            </head>
            
            <body>
                
                <h1>Transformation du joueur </h1>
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

    <!--ce template sapplique sur les elements jr:partie il cree une ligne de table html (tr) dans laquelle il cree 4
     cellules (td) et la date de la partie et le statut de la partie et le score obtenu et la duree en secondes-->
    <xsl:template match="jr:partie">
        
        <tr>
            <td> <xsl:value-of select="jr:date/text()"/> </td>
            <td> <xsl:value-of select="@statut"/> </td>
            <td> <xsl:value-of select="jr:score/text()"/> </td>
            <td> <xsl:value-of select="jr:duree/text()"/> </td>
        </tr>
        
    </xsl:template>
    
</xsl:stylesheet>