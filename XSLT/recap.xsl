<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0"
        xmlns:jr="http://www.univ-grenoble-alpes.fr/l3miage/joueur">

    <xsl:output method="xml"/>

    <!-- Le template principal
    - crée l'élément racine recapitulatif
    - applique les templates sur chaque élément jr:partie du joueur
    -->
    <xsl:template match="/">
        <recapitulatif>
            <xsl:apply-templates select="//jr:partie"/>
        </recapitulatif>
    </xsl:template>

    <!-- Ce template s'applique sur les éléments jr:partie
    Il crée un élément partie contenant
    - le pseudo du joueur (chemin absolu //jr:pseudo, le pseudo est unique dans le document)
    - la date de la partie
    - le score obtenu
    -->
    <xsl:template match="jr:partie">
        <partie>
            <joueur><xsl:value-of select="//jr:pseudo/text()"/></joueur>
            <date><xsl:value-of select="jr:date/text()"/></date>
            <score><xsl:value-of select="jr:score/text()"/></score>
        </partie>
    </xsl:template>

</xsl:stylesheet>